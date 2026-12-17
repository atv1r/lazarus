using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Lazarus
{
    public class ZombieSpawner : MonoBehaviour
    {
        public float worldRadius = 350f;

        private readonly List<Zombie> alive = new List<Zombie>();
        private int wave;
        private int remaining;
        private float nextSpawn;

        public int AliveCount => alive.Count;
        public int Remaining => remaining;

        public void BeginWave(int waveNumber, int count)
        {
            wave = waveNumber;
            remaining = count;
            nextSpawn = Time.time + 1f;
        }

        private void Update()
        {
            if (remaining <= 0 || Game.Player == null) return;
            if (Time.time < nextSpawn) return;

            SpawnOne();
            remaining--;
            nextSpawn = Time.time + Mathf.Max(0.55f, 2.6f - wave * 0.12f);
        }

        private void SpawnOne()
        {
            Vector3 player = Game.Player.transform.position;
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(55f, 105f);

            Vector3 point = player + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
            point.x = Mathf.Clamp(point.x, -worldRadius, worldRadius);
            point.z = Mathf.Clamp(point.z, -worldRadius, worldRadius);

            if (NavMesh.SamplePosition(point, out NavMeshHit hit, 16f, NavMesh.AllAreas))
                point = hit.position;
            else
                point = player + Game.Player.transform.forward * 35f;

            Zombie.Create(point, wave);
        }

        public void Register(Zombie zombie)
        {
            if (zombie != null && !alive.Contains(zombie)) alive.Add(zombie);
        }

        public void Unregister(Zombie zombie)
        {
            alive.Remove(zombie);
        }

        /// <summary>Конец волны: больше никого не спавним и убираем выживших с карты.</summary>
        public void StopWave()
        {
            remaining = 0;

            var copy = new List<Zombie>(alive);
            foreach (var zombie in copy)
                if (zombie != null) Destroy(zombie.gameObject);
            alive.Clear();
        }
    }
}
