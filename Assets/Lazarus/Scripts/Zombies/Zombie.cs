using UnityEngine;
using UnityEngine.AI;

namespace Lazarus
{
    public class Zombie : MonoBehaviour
    {
        public Health health;
        public NavMeshAgent agent;
        public ZombieRig rig;
        public ZombieKind kind = ZombieKind.Walker;
        public ZombieProfile profile;
        public int round = 1;
        public float damage = 9f;
        public float attackInterval = 1.25f;
        public float moveSpeed = 2f;
        public float attackRange = 1.9f;
        public float height = 1.8f;
        public float scale = 1f;

        private bool dead;
        private float nextAttack;
        private float nextRepath;
        private Vector3 lastDestination;
        private bool hasDestination;
        private float nextWander;
        private float nextSpit;
        private bool aggro;

        private Vector3 lastHitPoint;
        private Vector3 lastHitDirection;
        private float lastHitPower = 1f;

        public bool IsDead => dead;
        public bool IsBoss => profile != null && profile.boss;
        public string Title => profile != null ? profile.title : "Зомби";

        /// <summary>Броня гасит часть урона в корпус, но голова всегда уязвима.</summary>
        public float ArmorFactor(bool headshot)
        {
            if (profile == null || headshot) return 1f;
            if (profile.armored) return 0.55f;
            if (profile.boss) return 0.8f;
            return 1f;
        }

        /// <summary>
        /// Запоминает точку и направление попадания — по ним тело отбрасывает регдолл.
        /// Сразу запускает кровь и отрыв куска плоти с обнажением костей в месте попадания.
        /// </summary>
        public void RegisterHit(Vector3 point, Vector3 direction, float power, int damage = 0, bool headshot = false)
        {
            lastHitPoint = point;
            lastHitDirection = direction;
            lastHitPower = power;
            if (!dead && rig != null) rig.OnHit(point, direction, damage, headshot);
        }

        public static Zombie Create(Vector3 position, int roundNumber, ZombieKind kind = ZombieKind.Walker, float bossHeight = 0f)
        {
            var go = new GameObject("Zombie_" + kind);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            var zombie = go.AddComponent<Zombie>();
            zombie.kind = kind;
            zombie.round = Mathf.Max(1, roundNumber);
            ZombieProfile p = ZombieProfiles.Get(kind);
            zombie.profile = p;

            int tier = kind == ZombieKind.Boss ? 3 : ZombieProfiles.TierForRound(zombie.round);
            float s;
            float hpMult = p.hpMult;
            float dmgMult = p.damageMult;
            if (p.boss)
            {
                float h = bossHeight > 0.01f ? Mathf.Clamp(bossHeight, 2f, 5f) : Random.Range(2f, 5f);
                s = h / 1.82f;
                zombie.height = h;
                float sizeK = Mathf.InverseLerp(2f, 5f, h);
                hpMult = p.hpMult * Mathf.Lerp(0.7f, 1.65f, sizeK);
                dmgMult = p.damageMult * Mathf.Lerp(0.85f, 1.3f, sizeK);
            }
            else
            {
                s = p.heightScale * Mathf.Lerp(0.96f, 1.06f, Random.value);
                zombie.height = 1.82f * s;
            }
            zombie.scale = s;

            zombie.rig = ZombieRig.Create(go.transform, Random.Range(0, 1 << 24), kind, tier, s, p.bulk);

            float baseHp = 70f + zombie.round * 15f + Mathf.Pow(zombie.round, 1.25f) * 2.2f;
            zombie.moveSpeed = p.boss
                ? (1.5f + Mathf.Min(zombie.round * 0.025f, 0.9f)) * Mathf.Lerp(0.82f, 1.06f, Mathf.InverseLerp(2f, 5f, zombie.height))
                : Mathf.Min(4.4f, 1.85f + zombie.round * 0.055f) * p.speedMult;
            zombie.damage = (7f + zombie.round * 1.05f) * dmgMult;
            zombie.attackInterval = p.attackInterval;
            zombie.attackRange = p.boss
                ? p.attackRange * (0.55f + 0.45f * s) * 1.05f
                : p.attackRange * Mathf.Max(0.95f, s);

            var hp = go.AddComponent<Health>();
            hp.max = Mathf.Round(baseHp * hpMult);
            hp.current = hp.max;
            hp.regenRate = 0f;
            hp.regenDelay = 999f;
            zombie.health = hp;
            hp.OnDeath += _ => zombie.Die();
            if (zombie.rig != null) zombie.rig.maxHp = hp.max;

            var nav = go.AddComponent<NavMeshAgent>();
            nav.speed = zombie.moveSpeed;
            nav.angularSpeed = 360f;
            nav.acceleration = 14f * Mathf.Clamp(s, 0.85f, 1.8f);
            nav.radius = p.crawler ? 0.32f : Mathf.Clamp(0.37f * Mathf.Max(1f, s) * (p.bulk > 1.2f ? 1.08f : 1f), 0.3f, 1.05f);
            nav.height = p.crawler ? 0.85f : Mathf.Clamp(1.85f * s, 1.3f, 5.2f);
            nav.stoppingDistance = Mathf.Max(0.70f, zombie.attackRange * 0.80f);
            nav.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
            nav.avoidancePriority = p.boss ? 5 : Random.Range(35, 80);
            nav.updateRotation = false;
            zombie.agent = nav;

            return zombie;
        }

        private void Start()
        {
            Game.Spawner?.Register(this);
            Game.Waves?.OnZombieSpawned(this);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (dead)
            {
                if (rig != null && rig.TickRagdoll(dt)) Destroy(gameObject);
                return;
            }

            if (rig != null && Game.Player != null)
                rig.SetNearPlayer((Game.Player.transform.position - transform.position).sqrMagnitude < 26f * 26f);

            if (Game.Player == null || Game.Player.health == null || Game.Player.health.IsDead)
            {
                UpdateIdle(dt);
                return;
            }

            Vector3 playerPos = Game.Player.transform.position;

            // На всякий случай: зомби внутри лагеря (например, отброшенный взрывом) выходит наружу.
            if (CampZone.Contains(transform.position))
            {
                aggro = false;
                Vector3 exit = CampZone.ClosestOutside(transform.position, 3f);
                if (NavMesh.SamplePosition(exit, out NavMeshHit exitHit, 6f, NavMesh.AllAreas)) exit = exitHit.position;
                MoveTo(exit, moveSpeed * 1.15f);
                float exitSpeed = agent != null && agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0f;
                if (exitSpeed > 0.05f && agent != null) FaceDirection(agent.velocity, dt);
                rig?.Animate(dt, exitSpeed, Time.time);
                return;
            }

            // В лагере зомби не видят игрока: теряют цель и бродят снаружи.
            if (CampZone.Contains(playerPos))
            {
                if (aggro || hasDestination)
                {
                    aggro = false;
                    hasDestination = false;
                    nextWander = 0f;
                    if (agent != null && agent.isOnNavMesh) agent.ResetPath();
                }
                UpdateIdle(dt);
                return;
            }

            if (!aggro)
            {
                aggro = true;
                hasDestination = false;
                nextSpit = Time.time + Random.Range(0.8f, 1.8f);
            }

            float dist = FlatDistance(transform.position, playerPos);

            // Плевун держит дистанцию и стреляет кислотой, пока видит игрока.
            if (profile.ranged && dist > attackRange && dist <= 23f && HasLineOfSight(playerPos))
            {
                if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
                FaceDirection(playerPos - transform.position, dt);
                if (Time.time >= nextSpit)
                {
                    nextSpit = Time.time + Random.Range(2.6f, 3.9f);
                    rig?.PlayAttack();
                    Spit(playerPos);
                }
                rig?.Animate(dt, 0f, Time.time);
                return;
            }

            // Погоня.
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                MoveTo(playerPos, moveSpeed);
            }
            else
            {
                Vector3 step = playerPos - transform.position;
                step.y = 0f;
                if (step.magnitude > 0.01f)
                {
                    Vector3 next = transform.position + step.normalized * moveSpeed * dt;
                    if (!InsideRvHull(next)) transform.position = next;
                    FaceDirection(step, dt);
                }
            }

            // Страховка на случай, если агент/физика всё же завели зомби внутрь корпуса RV.
            PushOutOfRv();

            float speed = 0f;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                speed = agent.velocity.magnitude;
            else
                speed = moveSpeed;

            if (agent != null && agent.isOnNavMesh && agent.velocity.sqrMagnitude > 0.05f)
                FaceDirection(agent.velocity, dt);
            else if (dist <= attackRange * 1.25f)
                FaceDirection(playerPos - transform.position, dt);

            rig?.Animate(dt, speed, Time.time);

            if (dist <= attackRange && Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackInterval;
                rig?.PlayAttack();
                // Доски на окнах дома на колёсах не дают зомби дотянуться до игрока внутри.
                // Ближний удар проверяет высоту и прямую видимость: сквозь корпус/крышу RV не достаёт,
                // а игрока на крыше нельзя ударить с земли.
                if (!RvController.PlayerProtected && CanMeleeHit(playerPos))
                {
                    if (IsBoss)
                        Effects.Impact(playerPos + Vector3.up * 0.8f, Vector3.up, new Color(1f, 0.55f, 0.2f));
                    Game.Player.health.Damage(damage, health);
                }
            }
        }

        private static readonly RaycastHit[] MeleeHits = new RaycastHit[24];

        /// <summary>Точка внутри салона RV (пол 0.78, потолок 4.0, ширина ±1.65): считается по локальным осям машины.</summary>
        private static bool InsideRvCabin(RvController rv, Vector3 worldPos)
        {
            if (rv == null) return false;
            Vector3 local = rv.transform.InverseTransformPoint(worldPos);
            return local.y > 0.42f && local.y < 4.05f &&
                   Mathf.Abs(local.x) < 1.62f && local.z > -5.0f && local.z < 4.95f;
        }

        /// <summary>
        /// Может ли зомби дотянуться до игрока рукой. Проверяется:
        /// 1) досягаемость по высоте (с земли до крыши RV не достать);
        /// 2) если игрок в салоне RV, а зомби снаружи — удар заблокирован, даже если рука проходит через проём окна/двери;
        /// 3) капсула игрока (CharacterController) по нескольким точкам: кисть/голова зомби → низ, центр, верх капсулы и голова;
        ///    сфера-луч радиусом 0.12 не должна упираться в стены/дверцы/корпус до цели.
        /// </summary>
        private bool CanMeleeHit(Vector3 playerPos)
        {
            bool crawler = profile != null && profile.crawler;
            float sc = Mathf.Max(0.9f, scale);

            // 1. Высота: игрок на крыше RV или высоко на платформе — с земли не достать.
            float vertical = playerPos.y - transform.position.y;
            float reachUp = (crawler ? 0.6f : 1.55f) * sc + 0.2f;
            if (vertical > reachUp) return false;
            if (vertical < -2.4f) return false;

            // 2. Игрок внутри салона, зомби снаружи — сквозь корпус/окна не дотянуться.
            RvController rv = Game.Rv != null ? Game.Rv : RvController.Instance;
            if (rv != null)
            {
                bool playerInCabin = InsideRvCabin(rv, playerPos + Vector3.up * 1.0f);
                bool zombieInCabin = InsideRvCabin(rv, transform.position + Vector3.up * 0.9f);
                if (playerInCabin != zombieInCabin) return false;
            }

            // 3. Капсула игрока из CharacterController.
            float axisBottom, axisTop, centerY, radius;
            Vector3 basePos = playerPos;
            CharacterController cc = Game.Player != null ? Game.Player.GetComponent<CharacterController>() : null;
            if (cc != null)
            {
                radius = Mathf.Max(0.2f, cc.radius);
                float height = Mathf.Max(cc.height, radius * 2f);
                centerY = cc.center.y;
                basePos = cc.transform.position;
                axisBottom = centerY - (height * 0.5f - radius);
                axisTop = centerY + (height * 0.5f - radius);
            }
            else
            {
                radius = 0.35f;
                centerY = 0.9f;
                axisBottom = 0.55f;
                axisTop = 1.25f;
            }

            Vector3 pBottom = basePos + Vector3.up * axisBottom;
            Vector3 pCenter = basePos + Vector3.up * centerY;
            Vector3 pTop = basePos + Vector3.up * axisTop;
            Vector3 pHead = basePos + Vector3.up * 1.6f;

            // Кисть (вытянутая вперёд рука) и голова как источники удара.
            Vector3 hand = transform.position + Vector3.up * ((crawler ? 0.45f : 1.15f) * sc) + transform.forward * (0.24f * sc);
            Vector3 head = rig != null
                ? rig.HeadPosition
                : transform.position + Vector3.up * ((crawler ? 0.55f : 1.45f) * sc);

            if (ReachClear(hand, pBottom) || ReachClear(hand, pCenter) || ReachClear(hand, pTop) || ReachClear(hand, pHead))
                return true;
            if (ReachClear(head, pCenter) || ReachClear(head, pTop) || ReachClear(head, pHead))
                return true;
            return false;
        }

        /// <summary>Свободен ли «кулак» (сфера 0.12) от источника до точки на теле игрока.</summary>
        private static bool ReachClear(Vector3 from, Vector3 target)
        {
            Vector3 d = target - from;
            float dist = d.magnitude;
            if (dist < 0.05f) return true;
            Vector3 dir = d / dist;
            int count = Physics.SphereCastNonAlloc(from, 0.12f, dir, MeleeHits, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = MeleeHits[i];
                Collider col = hit.collider;
                if (col == null || col.isTrigger) continue;
                if (col.GetComponentInParent<Zombie>() != null) continue;
                if (col.GetComponentInParent<FirstPersonController>() != null) continue;
                if (col.GetComponentInParent<WorldTerrain.TerrainSurface>() != null) continue;
                // Препятствие только если оно реально встретилось до цели (касание у самой цели не в счёт).
                if (hit.distance < dist - 0.06f) return false;
            }
            return true;
        }

        /// <summary>Есть ли на отрезке между точками непрозрачная преграда (кроме зомби, игрока и рельефа).</summary>
        public static bool LineBlocked(Vector3 from, Vector3 to)
        {
            Vector3 d = to - from;
            float dist = d.magnitude;
            if (dist < 0.05f) return false;
            RaycastHit[] hits = Physics.RaycastAll(from, d / dist, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider col = hits[i].collider;
                if (col == null || col.isTrigger) continue;
                if (col.GetComponentInParent<Zombie>() != null) continue;
                if (col.GetComponentInParent<FirstPersonController>() != null) continue;
                if (col.GetComponentInParent<WorldTerrain.TerrainSurface>() != null) continue;
                return true;
            }
            return false;
        }

        /// <summary>Находится ли точка внутри габарита корпуса RV (не на крыше).</summary>
        private static bool InsideRvHull(Vector3 worldPos)
        {
            RvController rv = Game.Rv != null ? Game.Rv : RvController.Instance;
            if (rv == null) return false;
            Vector3 local = rv.transform.InverseTransformPoint(worldPos);
            return local.y < 3.95f && Mathf.Abs(local.x) < 2.0f && local.z > -5.45f && local.z < 5.35f;
        }

        /// <summary>Выталкивает зомби из габарита RV, если он оказался внутри (навигация/физика не сработали).</summary>
        private void PushOutOfRv()
        {
            RvController rv = Game.Rv != null ? Game.Rv : RvController.Instance;
            if (rv == null) return;
            Vector3 local = rv.transform.InverseTransformPoint(transform.position);
            if (local.y >= 3.95f || Mathf.Abs(local.x) >= 2.0f || local.z <= -5.45f || local.z >= 5.35f) return;

            float right = 2.0f - local.x, left = local.x + 2.0f;
            float front = 5.35f - local.z, back = local.z + 5.45f;
            float best = right;
            int mode = 0;
            if (left < best) { best = left; mode = 1; }
            if (front < best) { best = front; mode = 2; }
            if (back < best) { best = back; mode = 3; }
            switch (mode)
            {
                case 0: local.x = 2.03f; break;
                case 1: local.x = -2.03f; break;
                case 2: local.z = 5.38f; break;
                default: local.z = -5.48f; break;
            }

            Vector3 world = rv.transform.TransformPoint(local);
            world.y = transform.position.y;
            transform.position = world;
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.Warp(world);
        }

        private void MoveTo(Vector3 destination, float speed)
        {
            if (agent == null || !agent.isOnNavMesh) return;
            agent.isStopped = false;
            agent.speed = speed;
            float now = Time.time;
            if (!hasDestination || now >= nextRepath || (destination - lastDestination).sqrMagnitude > 0.64f)
            {
                agent.SetDestination(destination);
                lastDestination = destination;
                nextRepath = now + 0.45f;
                hasDestination = true;
            }
        }

        private void UpdateIdle(float dt)
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.speed = moveSpeed * 0.32f;
                if (Time.time >= nextWander)
                {
                    nextWander = Time.time + Random.Range(2.6f, 6.5f);
                    Vector3 candidate = transform.position +
                        new Vector3(Random.Range(-9f, 9f), 0f, Random.Range(-9f, 9f));
                    if (CampZone.Contains(candidate)) candidate = CampZone.ClosestOutside(candidate, 3f);
                    if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 8f, NavMesh.AllAreas))
                    {
                        Vector3 dest = hit.position;
                        if (CampZone.Contains(dest)) dest = CampZone.ClosestOutside(dest, 3f);
                        agent.SetDestination(dest);
                    }
                }
                if (agent.velocity.sqrMagnitude > 0.05f) FaceDirection(agent.velocity, dt);
            }
            PushOutOfRv();

            float speed = agent != null && agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0f;
            rig?.Animate(dt, speed, Time.time);
        }

        private void FaceDirection(Vector3 dir, float dt)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0004f) return;
            Quaternion target = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, 1f - Mathf.Exp(-9f * dt));
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        private bool HasLineOfSight(Vector3 playerPos)
        {
            Vector3 origin = rig != null ? rig.HeadPosition : transform.position + Vector3.up * 1.45f;
            Vector3 target = playerPos + Vector3.up * 1.15f;
            Vector3 dir = target - origin;
            float dist = dir.magnitude;
            if (dist < 0.1f) return true;
            dir /= dist;

            RaycastHit[] hits = Physics.RaycastAll(origin, dir, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider col = hits[i].collider;
                if (col == null) continue;
                if (col.GetComponentInParent<Zombie>() != null) continue;
                if (col.GetComponentInParent<FirstPersonController>() != null) continue;
                return false;
            }
            return true;
        }

        private void Spit(Vector3 playerPos)
        {
            Vector3 from = rig != null ? rig.HeadPosition : transform.position + Vector3.up * 1.5f;
            Vector3 target = playerPos + Vector3.up * 1.15f;
            float dist = Vector3.Distance(from, target);
            AcidProjectile.Spawn(this, from, target, damage * 0.85f, 0.75f + dist * 0.018f);
        }

        private void Die()
        {
            if (dead) return;
            dead = true;

            Game.Spawner?.Unregister(this);
            Game.Waves?.OnZombieKilled(this);
            Game.Kills++;
            Game.AddCoins(100); // монеты за убийство зомби
            int baseScore = profile != null ? profile.score : 10;
            Game.Score += baseScore + round * 2;

            if (agent != null && agent.enabled) agent.enabled = false;

            Vector3 deathPos = transform.position;

            if (rig != null)
            {
                Vector3 point = lastHitPoint.sqrMagnitude > 0.0001f ? lastHitPoint : transform.position + Vector3.up * 1.1f;
                Vector3 dir = lastHitDirection.sqrMagnitude > 0.0001f ? lastHitDirection : -transform.forward;
                rig.BecomeRagdoll(point, dir, lastHitPower);
            }
            else
            {
                Destroy(gameObject);
            }

            if (profile != null && profile.explodes)
            {
                Effects.ToxicBurst(deathPos + Vector3.up * 0.9f, 1.9f);
                if (Game.Player != null && Game.Player.health != null && !Game.Player.health.IsDead && !CampZone.PlayerInside)
                {
                    float d = Vector3.Distance(Game.Player.transform.position, deathPos);
                    Vector3 burstFrom = deathPos + Vector3.up * 0.9f;
                    Vector3 burstTo = Game.Player.transform.position + Vector3.up * 1.1f;
                    if (d <= 4.8f && !LineBlocked(burstFrom, burstTo))
                    {
                        Game.Player.health.Damage(damage * 0.9f, health);
                        Game.Message("Толстяк взорвался кислотой!");
                    }
                }
            }

            if (IsBoss)
            {
                GameStats.BossKills++;
                Game.Message("МУТАНТ ПОВЕРЖЕН!");
            }

            DropLoot(deathPos);
        }

        private void DropLoot(Vector3 deathPos)
        {
            Vector3 dropPos = new Vector3(deathPos.x, deathPos.y + 0.02f, deathPos.z);
            float scoreMult = profile != null ? Mathf.Max(1f, profile.score / 10f) : 1f;

            // Оружие, которым убили именно этого зомби: патроны выпадают строго под него.
            WeaponDef killer = WeaponController.LastDamageWeapon;
            if (killer != null && Time.time - WeaponController.LastDamageTime > 2.5f) killer = null;
            if (killer != null && killer.kind == WeaponKind.Melee) killer = null;
            bool hasKiller = killer != null;

            if (IsBoss)
            {
                ScrapPickup.Create(dropPos, 30 + round * 4, ScrapPickup.DropLifetime);
                ScrapPickup.Create(dropPos + new Vector3(0.45f, 0f, 0.25f), 20 + round * 3, ScrapPickup.DropLifetime);
                for (int i = 0; i < 2; i++)
                {
                    WeaponDef def = hasKiller ? killer : WeaponDatabase.RandomWeapon();
                    int amount = Mathf.Max(6, Mathf.RoundToInt(def.ammoPerPickup * Random.Range(0.6f, 1.2f)));
                    WeaponPickup.Create(dropPos + Vector3.up * 0.23f + new Vector3(i * 0.38f, 0f, 0.25f),
                        def, true, amount, null, WeaponPickup.DropLifetime);
                }
                WeaponPickup.Create(dropPos + Vector3.up * 0.23f + new Vector3(-0.32f, 0f, 0.25f),
                    WeaponDatabase.RandomWeapon(), false, 0, null, WeaponPickup.DropLifetime);
                return;
            }

            if (Random.value < 0.45f)
                ScrapPickup.Create(dropPos, Mathf.Max(3, Mathf.RoundToInt((4 + round * 2) * scoreMult)),
                    ScrapPickup.DropLifetime);

            if (hasKiller)
            {
                // Патроны под оружие убийства; количество случайное, зависит от типа патронов ствола.
                if (Random.value < 0.32f)
                {
                    // Доля от обычного подбора патронов; для дробовиков меньше, для гранатомётов — 1–2 заряда.
                    int basePickup = Mathf.Max(1, killer.ammoPerPickup);
                    float frac = Random.Range(0.25f, 0.75f);
                    if (killer.pellets > 1) frac *= 0.6f;
                    int amount = Mathf.Clamp(Mathf.RoundToInt(basePickup * frac), 1, basePickup);
                    if (killer.kind == WeaponKind.Explosive) amount = Mathf.Clamp(amount, 1, 2);
                    WeaponPickup.Create(dropPos + Vector3.up * 0.23f, killer, true, amount, null, WeaponPickup.DropLifetime);
                }
            }
            else if (Random.value < 0.07f)
            {
                // Убийство без огнестрела (наезд, шипы, взрыв): изредка случайные патроны.
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(dropPos + Vector3.up * 0.23f, def, true, Mathf.Max(6, def.ammoPerPickup / 3),
                    null, WeaponPickup.DropLifetime);
            }

            if (Random.value < 0.03f)
                WeaponPickup.Create(dropPos + Vector3.up * 0.23f, WeaponDatabase.RandomWeapon(), false, 0, null,
                    WeaponPickup.DropLifetime);
        }
    }
}
