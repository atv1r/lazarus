using UnityEngine;
using UnityEngine.InputSystem;

namespace Lazarus
{
    /// <summary>
    /// Волны: сначала пауза (день, можно искать оружие), потом волна (ночь).
    /// После волны снова обязательная пауза — F позволяет её пропустить.
    /// </summary>
    public class WaveDirector : MonoBehaviour
    {
        public enum Phase { Preparation, Wave }

        public Phase phase = Phase.Preparation;
        public int waveNumber = 1;
        public int targetKills;
        public int kills;
        public float timer;

        public float firstPreparationSeconds = 40f;
        public float betweenWavesSeconds = 45f;
        public int baseWaveKills = 8;

        private void Start()
        {
            timer = firstPreparationSeconds;
            Game.Environment.SetNight(false);
        }

        private void Update()
        {
            timer -= Time.deltaTime;

            if (phase == Phase.Preparation)
            {
                bool skip = Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
                if (timer <= 0f || skip) StartWave();
            }
            else if (kills >= targetKills)
            {
                EndWave();
            }
        }

        private void StartWave()
        {
            phase = Phase.Wave;
            kills = 0;
            targetKills = baseWaveKills + waveNumber * 4;
            Game.Environment.SetNight(true);
            Game.Spawner.BeginWave(waveNumber, targetKills + 3);
            Game.Message("ВОЛНА " + waveNumber + " — выживи! Убито " + kills + "/" + targetKills);
        }

        private void EndWave()
        {
            phase = Phase.Preparation;
            waveNumber++;
            timer = betweenWavesSeconds;
            Game.Spawner?.StopWave();
            Game.Environment.SetNight(false);

            if (Game.Player != null && Game.Player.health != null)
                Game.Player.health.Heal(25f);

            Game.Message("Волна отражена! Пауза: армия подтягивается. Ищи оружие и патроны [F — пропустить]");
        }

        public void OnZombieKilled()
        {
            if (phase == Phase.Wave) kills++;
        }

        /// <summary>Перекантоваться у костра: сразу начать волну вместо ожидания таймера.</summary>
        public void SkipPreparation()
        {
            if (phase != Phase.Preparation) return;
            StartWave();
        }
    }
}
