using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Бесконечные раунды без пауз. Зомби появляются постоянно, а раунд повышается после
    /// определённого числа убийств: зомби становятся крепче, злее и мутированнее.
    /// Перевести дух можно только в безопасной зоне лагеря.
    /// </summary>
    public class WaveDirector : MonoBehaviour
    {
        public int roundNumber = 1;
        public int targetKills;
        public int kills;
        public int totalKills;

        public Zombie Boss { get; private set; }

        private bool wasInCamp;

        private void Start()
        {
            Game.Environment?.SetNightInstant(true);
            wasInCamp = CampZone.PlayerInside;
            BeginRound(1);
        }

        private void Update()
        {
            if (Game.Player == null) return;

            bool inside = CampZone.Contains(Game.Player.transform.position);
            if (inside != wasInCamp)
            {
                wasInCamp = inside;
                Game.Message(inside
                    ? "ЛАГЕРЬ: зомби тебя не видят. Можно перевести дух у костра."
                    : "Ты вышел из лагеря — зомби почуяли добычу!");
            }

            if (kills >= targetKills)
                BeginRound(roundNumber + 1);
        }

        private void BeginRound(int round)
        {
            roundNumber = Mathf.Max(1, round);
            kills = 0;
            Boss = null;
            targetKills = RoundZombieCount(roundNumber);

            Game.Spawner?.BeginRound(roundNumber, targetKills);

            if (Random.value < ZombieProfiles.BossChance(roundNumber))
                Game.Spawner?.QueueBoss();

            // Раунд появляется белым текстом ниже прицела и исчезает.
            Game.Hud?.ShowRoundBanner(roundNumber);
        }

        /// <summary>Сколько зомби нужно убить, чтобы перейти на следующий раунд.</summary>
        public static int RoundZombieCount(int round)
        {
            round = Mathf.Max(1, round);
            return 8 + round * 4 + Mathf.RoundToInt(round * round * 0.1f);
        }

        public static int KillsForNextRound(int round)
        {
            return RoundZombieCount(round);
        }

        public void OnZombieSpawned(Zombie zombie)
        {
            if (zombie == null || !zombie.IsBoss) return;
            Boss = zombie;
            Game.Message("МУТАНТ-ГИГАНТ (" + zombie.height.ToString("0.0") + " м) ПРИБЛИЖАЕТСЯ!");
        }

        public void OnZombieKilled(Zombie zombie)
        {
            kills++;
            totalKills++;
            if (zombie != null && Boss == zombie)
                Boss = null;
        }
    }
}
