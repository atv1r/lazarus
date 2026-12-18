using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Lazarus
{
    /// <summary>
    /// Пассивный постоянный спавн зомби недалеко от игрока. Раунд повышается по числу убийств
    /// в WaveDirector; пока игрок в лагере, новые зомби не появляются.
    /// </summary>
    public class ZombieSpawner : MonoBehaviour
    {
        public float worldRadius = 350f;

        private readonly List<Zombie> alive = new List<Zombie>();
        private int round = 1;
        private float nextSpawn;
        private bool bossPending;

        public int AliveCount => alive.Count;

        public void BeginRound(int roundNumber, int count = 0)
        {
            round = Mathf.Max(1, roundNumber);
            nextSpawn = Time.time + 0.8f;
            bossPending = false;
        }

        /// <summary>В этом раунде гарантированно заспавнить одного мутанта (вместо обычного зомби).</summary>
        public void QueueBoss()
        {
            bossPending = true;
        }

        private int MaxAlive => Mathf.Min(42, 8 + round * 2);

        private void Update()
        {
            if (Game.Player == null) return;
            if (Game.Player.health == null || Game.Player.health.IsDead) return;
            if (CampZone.PlayerInside) return;
            if (Time.time < nextSpawn) return;

            if (alive.Count >= MaxAlive)
            {
                nextSpawn = Time.time + 0.35f;
                return;
            }

            if (bossPending)
            {
                bossPending = false;
                SpawnBoss();
            }
            else
            {
                SpawnOne();
            }

            float baseInterval = Mathf.Max(0.5f, 1.9f - round * 0.05f);
            nextSpawn = Time.time + baseInterval * Random.Range(0.8f, 1.2f);
        }

        private void SpawnOne()
        {
            Vector3 point = FindSpawnPoint(15f, 32f);
            ZombieKind kind = ZombieProfiles.RollKind(round);
            Zombie.Create(point, round, kind);
        }

        private void SpawnBoss()
        {
            // 2–5 м, но чаще встречаются мутанты 2–3 м, а пятиметровые — совсем редкость.
            float height = Mathf.Lerp(2f, 5f, Mathf.Pow(Random.value, 1.6f));
            Vector3 point = FindSpawnPoint(18f, 36f);
            Zombie.Create(point, round, ZombieKind.Boss, height);
        }

        private Vector3 FindSpawnPoint(float minDistance, float maxDistance)
        {
            Vector3 player = Game.Player != null ? Game.Player.transform.position : Vector3.zero;
            Camera view = Game.Player != null ? Game.Player.viewCamera : null;
            Vector3 viewForward = Vector3.zero;
            if (view != null)
            {
                viewForward = view.transform.forward;
                viewForward.y = 0f;
                if (viewForward.sqrMagnitude > 0.001f) viewForward.Normalize();
            }

            for (int attempt = 0; attempt < 20; attempt++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float distance = Random.Range(minDistance, maxDistance);
                Vector3 candidate = player + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                candidate.x = Mathf.Clamp(candidate.x, -worldRadius, worldRadius);
                candidate.z = Mathf.Clamp(candidate.z, -worldRadius, worldRadius);
                if (CampZone.Contains(candidate)) continue;

                // Не даём зомби появляться прямо перед глазами вблизи игрока.
                if (viewForward.sqrMagnitude > 0.001f && distance < 27f)
                {
                    Vector3 toCandidate = candidate - player;
                    toCandidate.y = 0f;
                    if (toCandidate.sqrMagnitude > 0.01f &&
                        Vector3.Dot(toCandidate.normalized, viewForward) > 0.5f)
                        continue;
                }

                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 16f, NavMesh.AllAreas) &&
                    IsValidSpawn(hit.position))
                    return hit.position;
            }

            // Запасной вариант: точка в стороне от лагеря, тоже только на открытой земле.
            Vector3 away = player - WorldLayout.Camp;
            away.y = 0f;
            if (away.sqrMagnitude < 1f) away = Vector3.forward;
            away.Normalize();
            Vector3 fallback = player + away * minDistance;
            fallback.x = Mathf.Clamp(fallback.x, -worldRadius, worldRadius);
            fallback.z = Mathf.Clamp(fallback.z, -worldRadius, worldRadius);
            if (CampZone.Contains(fallback)) fallback = CampZone.ClosestOutside(fallback, 6f);
            if (NavMesh.SamplePosition(fallback, out NavMeshHit fbHit, 20f, NavMesh.AllAreas) &&
                IsValidSpawn(fbHit.position))
                return fbHit.position;

            // Перебор колец вокруг игрока, пока не найдём открытую землю вне построек.
            float[] radii = { minDistance, minDistance + 7f, maxDistance, maxDistance + 12f };
            for (int ring = 0; ring < radii.Length; ring++)
            {
                for (int step = 0; step < 24; step++)
                {
                    float angle = (step + ring * 7f) * 15f * Mathf.Deg2Rad;
                    Vector3 candidate = player + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radii[ring];
                    candidate.x = Mathf.Clamp(candidate.x, -worldRadius, worldRadius);
                    candidate.z = Mathf.Clamp(candidate.z, -worldRadius, worldRadius);
                    if (CampZone.Contains(candidate)) continue;
                    if (NavMesh.SamplePosition(candidate, out NavMeshHit ringHit, 14f, NavMesh.AllAreas) &&
                        IsValidSpawn(ringHit.position))
                        return ringHit.position;
                }
            }

            // Последний резерв: гарантированно ставим на высоту земли, а не на крышу или в текстуру.
            WorldGenerator world = Game.World;
            if (world != null)
            {
                fallback.y = world.Ground(fallback.x, fallback.z);
                if (!world.IsOutdoorGround(fallback, 0.6f)) fallback = world.RandomLootPoint();
            }
            return fallback;
        }

        private static bool IsValidSpawn(Vector3 position)
        {
            if (CampZone.Contains(position)) return false;
            WorldGenerator world = Game.World;
            if (world != null)
            {
                // Только открытая земля: не крыша, не интерьер, не зарезервированная постройка.
                if (!world.IsOutdoorGround(position, 0.8f)) return false;
                float ground = world.Ground(position.x, position.z);
                if (Mathf.Abs(position.y - ground) > 1.2f) return false;
                // Не спавним вплотную к стене/мебели.
                Vector3 check = new Vector3(position.x, ground + 0.5f, position.z);
                if (Physics.CheckSphere(check, 0.36f, ~0, QueryTriggerInteraction.Ignore)) return false;
            }
            return true;
        }

        public void Register(Zombie zombie)
        {
            if (zombie != null && !alive.Contains(zombie)) alive.Add(zombie);
        }

        public void Unregister(Zombie zombie)
        {
            alive.Remove(zombie);
        }
    }
}
