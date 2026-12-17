using UnityEngine;

namespace Lazarus
{
    /// <summary>Типы зомби. Обычные варианты появляются по мере роста раундов, босс — редкий мутант 2–5 м.</summary>
    public enum ZombieKind
    {
        Walker,
        Runner,
        Crawler,
        Bloater,
        Spitter,
        Armored,
        Boss
    }

    /// <summary>Боевой и визуальный профиль конкретного типа зомби.</summary>
    public class ZombieProfile
    {
        public ZombieKind kind;
        public string title;
        public float hpMult = 1f;
        public float damageMult = 1f;
        public float speedMult = 1f;
        public float attackRange = 1.9f;
        public float attackInterval = 1.3f;
        public float heightScale = 1f;
        public float bulk = 1f;
        public int score = 10;
        public bool ranged;
        public bool explodes;
        public bool armored;
        public bool crawler;
        public bool boss;
    }

    public static class ZombieProfiles
    {
        private static readonly ZombieProfile Walker = new ZombieProfile
        {
            kind = ZombieKind.Walker, title = "Ходок",
            hpMult = 1f, damageMult = 1f, speedMult = 1f,
            attackRange = 1.9f, attackInterval = 1.35f, heightScale = 1.02f, bulk = 1f, score = 10
        };

        private static readonly ZombieProfile Runner = new ZombieProfile
        {
            kind = ZombieKind.Runner, title = "Бегун",
            hpMult = 0.66f, damageMult = 0.86f, speedMult = 1.72f,
            attackRange = 1.75f, attackInterval = 0.85f, heightScale = 0.97f, bulk = 0.9f, score = 16
        };

        private static readonly ZombieProfile Crawler = new ZombieProfile
        {
            kind = ZombieKind.Crawler, title = "Ползун",
            hpMult = 0.48f, damageMult = 0.78f, speedMult = 1.14f,
            attackRange = 1.65f, attackInterval = 1.0f, heightScale = 1.0f, bulk = 0.92f, score = 14,
            crawler = true
        };

        private static readonly ZombieProfile Bloater = new ZombieProfile
        {
            kind = ZombieKind.Bloater, title = "Толстяк",
            hpMult = 2.85f, damageMult = 1.12f, speedMult = 0.66f,
            attackRange = 2.05f, attackInterval = 1.85f, heightScale = 1.16f, bulk = 1.42f, score = 30,
            explodes = true
        };

        private static readonly ZombieProfile Spitter = new ZombieProfile
        {
            kind = ZombieKind.Spitter, title = "Плевун",
            hpMult = 0.92f, damageMult = 0.95f, speedMult = 0.84f,
            attackRange = 1.85f, attackInterval = 1.5f, heightScale = 1.0f, bulk = 0.96f, score = 25,
            ranged = true
        };

        private static readonly ZombieProfile Armored = new ZombieProfile
        {
            kind = ZombieKind.Armored, title = "Броневик",
            hpMult = 1.85f, damageMult = 1.1f, speedMult = 0.82f,
            attackRange = 2.0f, attackInterval = 1.5f, heightScale = 1.08f, bulk = 1.14f, score = 28,
            armored = true
        };

        private static readonly ZombieProfile Boss = new ZombieProfile
        {
            kind = ZombieKind.Boss, title = "МУТАНТ",
            hpMult = 8.5f, damageMult = 1.85f, speedMult = 0.9f,
            attackRange = 2.2f, attackInterval = 2.2f, heightScale = 2f, bulk = 1.75f, score = 250,
            boss = true
        };

        public static ZombieProfile Get(ZombieKind kind)
        {
            switch (kind)
            {
                case ZombieKind.Runner: return Runner;
                case ZombieKind.Crawler: return Crawler;
                case ZombieKind.Bloater: return Bloater;
                case ZombieKind.Spitter: return Spitter;
                case ZombieKind.Armored: return Armored;
                case ZombieKind.Boss: return Boss;
                default: return Walker;
            }
        }

        /// <summary>Вероятность босса за раунд: с 1 по 24 — от 0 до 2%, с 25 — 5%.</summary>
        public static float BossChance(int round)
        {
            if (round >= 25) return 0.05f;
            return Mathf.Lerp(0f, 0.02f, Mathf.Clamp01((round - 1) / 23f));
        }

        /// <summary>Случайный обычный тип с учётом номера раунда.</summary>
        public static ZombieKind RollKind(int round)
        {
            float runner = round >= 2 ? Mathf.Min(0.30f, 0.08f + round * 0.012f) : 0f;
            float crawler = round >= 3 ? Mathf.Min(0.16f, 0.05f + round * 0.007f) : 0f;
            float spitter = round >= 5 ? Mathf.Min(0.12f, 0.03f + round * 0.007f) : 0f;
            float bloater = round >= 6 ? Mathf.Min(0.10f, 0.02f + round * 0.006f) : 0f;
            float armored = round >= 8 ? Mathf.Min(0.14f, 0.02f + round * 0.008f) : 0f;

            float roll = Random.value;
            if (roll < runner) return ZombieKind.Runner;
            roll -= runner;
            if (roll < crawler) return ZombieKind.Crawler;
            roll -= crawler;
            if (roll < spitter) return ZombieKind.Spitter;
            roll -= spitter;
            if (roll < bloater) return ZombieKind.Bloater;
            roll -= bloater;
            if (roll < armored) return ZombieKind.Armored;
            return ZombieKind.Walker;
        }

        /// <summary>Чем дальше, тем сильнее разложение и мутации внешности (0..3).</summary>
        public static int TierForRound(int round)
        {
            if (round >= 20) return 3;
            if (round >= 12) return 2;
            if (round >= 5) return 1;
            return 0;
        }
    }
}
