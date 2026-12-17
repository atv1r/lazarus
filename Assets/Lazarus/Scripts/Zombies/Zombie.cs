using UnityEngine;
using UnityEngine.AI;

namespace Lazarus
{
    public class Zombie : MonoBehaviour
    {
        public Health health;
        public NavMeshAgent agent;
        public ZombieRig rig;
        public int wave = 1;
        public float damage = 9f;
        public float attackInterval = 1.25f;
        public float moveSpeed = 2f;

        private bool dead;
        private float nextAttack;
        private float nextRepath;
        private Vector3 lastDestination;
        private bool hasDestination;

        private Vector3 lastHitPoint;
        private Vector3 lastHitDirection;
        private float lastHitPower = 1f;

        public bool IsDead => dead;

        /// <summary>Запоминает точку и направление попадания — по ним тело отбрасывает регдолл.</summary>
        public void RegisterHit(Vector3 point, Vector3 direction, float power)
        {
            lastHitPoint = point;
            lastHitDirection = direction;
            lastHitPower = power;
        }

        public static Zombie Create(Vector3 position, int waveNumber)
        {
            var go = new GameObject("Zombie");
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            var zombie = go.AddComponent<Zombie>();
            zombie.wave = waveNumber;
            zombie.moveSpeed = Mathf.Min(4.2f, 1.9f + waveNumber * 0.09f);
            zombie.damage = 8f + waveNumber * 0.8f;
            zombie.rig = ZombieRig.Create(go.transform, Random.Range(0, 1 << 24));

            var hp = go.AddComponent<Health>();
            hp.max = 100f + waveNumber * 18f;
            hp.current = hp.max;
            hp.regenRate = 0f;
            zombie.health = hp;
            hp.OnDeath += _ => zombie.Die();

            var nav = go.AddComponent<NavMeshAgent>();
            nav.speed = zombie.moveSpeed;
            nav.angularSpeed = 540f;
            nav.acceleration = 14f;
            nav.radius = 0.38f;
            nav.height = 1.85f;
            nav.stoppingDistance = 1.5f;
            nav.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
            zombie.agent = nav;

            return zombie;
        }

        private void Start()
        {
            Game.Spawner?.Register(this);
        }

        private void Update()
        {
            if (dead)
            {
                if (rig != null && rig.TickRagdoll(Time.deltaTime)) Destroy(gameObject);
                return;
            }

            float dt = Time.deltaTime;

            if (Game.Player == null || Game.Player.health == null || Game.Player.health.IsDead)
            {
                rig?.Animate(dt, 0f, Time.time);
                return;
            }

            Vector3 target = Game.Player.transform.position;

            if (agent != null && agent.isOnNavMesh)
            {
                // Пересчёт пути не каждый кадр, а при смене цели или раз в полсекунды:
                // иначе десяток агентов на большом NavMesh съедает весь кадр.
                float now = Time.time;
                if (!hasDestination || now >= nextRepath || (target - lastDestination).sqrMagnitude > 0.64f)
                {
                    agent.SetDestination(target);
                    lastDestination = target;
                    nextRepath = now + 0.5f;
                    hasDestination = true;
                }
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * dt);
            }

            float speed = 0f;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                speed = agent.velocity.magnitude;
            else
                speed = moveSpeed;
            rig?.Animate(dt, speed, Time.time);

            Vector3 toPlayer = target - transform.position;
            toPlayer.y = 0f;

            if (toPlayer.magnitude <= 1.9f && Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackInterval;
                rig?.PlayAttack();
                Game.Player.health.Damage(damage, health);
            }
        }

        private void Die()
        {
            if (dead) return;
            dead = true;

            Game.Spawner?.Unregister(this);
            Game.Waves?.OnZombieKilled();
            Game.Kills++;
            Game.Score += 10 + wave * 2;

            if (agent != null && agent.enabled) agent.enabled = false;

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

            Vector3 dropPos = new Vector3(transform.position.x, transform.position.y + 0.02f, transform.position.z);

            if (Random.value < 0.45f)
            {
                ScrapPickup.Create(dropPos, 4 + wave * 2);
            }

            if (Random.value < 0.14f)
            {
                WeaponDef def = WeaponDatabase.RandomWeapon();
                WeaponPickup.Create(dropPos + Vector3.up * 0.23f, def, true, Mathf.Max(8, def.ammoPerPickup / 2));
            }

            if (Random.value < 0.03f)
                WeaponPickup.Create(dropPos + Vector3.up * 0.23f, WeaponDatabase.RandomWeapon());
        }
    }
}
