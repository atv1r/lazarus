using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    public enum AchievementId
    {
        None = 0,
        Play15,
        Kills25,
        Wave3,
        Boss1,
        Coins250,
        Play60,
        Kills150,
        Wave6,
        Boss3,
        Coins1500,
        Play180,
        Kills500,
        Wave10,
        Boss10,
        Coins5000
    }

    public enum AchievementTier { Easy, Medium, Hard }

    public class AchievementDef
    {
        public AchievementId id;
        public string title;
        public string description;
        public AchievementTier tier;
    }

    /// <summary>
    /// Общая статистика забега и достижения. Часть одежды в гардеробе открывается за достижения:
    /// лёгкие (первые минуты, 25 убийств, 3-я волна), средние (час игры, 150 убийств, 6-я волна,
    /// 3 мутанта, 1500 монет) и сложные (3 часа, 500 убийств, 10-я волна, 10 мутантов, 5000 монет).
    /// </summary>
    public static class GameStats
    {
        public static float PlaySeconds;
        public static int BossKills;
        public static int CoinsEarned;
        public static int BestWave = 1;

        private static readonly HashSet<AchievementId> Unlocked = new HashSet<AchievementId>();

        public static readonly AchievementDef[] Achievements =
        {
            new AchievementDef { id = AchievementId.Play15, title = "Первые шаги", tier = AchievementTier.Easy,
                description = "Провести в игре 15 минут." },
            new AchievementDef { id = AchievementId.Kills25, title = "Чистильщик", tier = AchievementTier.Easy,
                description = "Убить 25 зомби." },
            new AchievementDef { id = AchievementId.Wave3, title = "Держим оборону", tier = AchievementTier.Easy,
                description = "Дожить до 3-й волны." },
            new AchievementDef { id = AchievementId.Boss1, title = "Гроза мутантов", tier = AchievementTier.Easy,
                description = "Убить мутанта-гиганта." },
            new AchievementDef { id = AchievementId.Coins250, title = "Первый заработок", tier = AchievementTier.Easy,
                description = "Заработать 250 монет." },

            new AchievementDef { id = AchievementId.Play60, title = "Своя в доску", tier = AchievementTier.Medium,
                description = "Провести в игре 1 час." },
            new AchievementDef { id = AchievementId.Kills150, title = "Гроза улиц", tier = AchievementTier.Medium,
                description = "Убить 150 зомби." },
            new AchievementDef { id = AchievementId.Wave6, title = "Ветеран волн", tier = AchievementTier.Medium,
                description = "Дожить до 6-й волны." },
            new AchievementDef { id = AchievementId.Boss3, title = "Охотник на гигантов", tier = AchievementTier.Medium,
                description = "Убить 3 мутантов-гигантов." },
            new AchievementDef { id = AchievementId.Coins1500, title = "Богач", tier = AchievementTier.Medium,
                description = "Заработать 1500 монет." },

            new AchievementDef { id = AchievementId.Play180, title = "Легенда Лазаря", tier = AchievementTier.Hard,
                description = "Провести в игре 3 часа." },
            new AchievementDef { id = AchievementId.Kills500, title = "Жнец", tier = AchievementTier.Hard,
                description = "Убить 500 зомби." },
            new AchievementDef { id = AchievementId.Wave10, title = "Непокорённый", tier = AchievementTier.Hard,
                description = "Дожить до 10-й волны." },
            new AchievementDef { id = AchievementId.Boss10, title = "Палач гигантов", tier = AchievementTier.Hard,
                description = "Убить 10 мутантов-гигантов." },
            new AchievementDef { id = AchievementId.Coins5000, title = "Крез пустошей", tier = AchievementTier.Hard,
                description = "Заработать 5000 монет." }
        };

        public static void Reset()
        {
            PlaySeconds = 0f;
            BossKills = 0;
            CoinsEarned = 0;
            BestWave = 1;
            Unlocked.Clear();
        }

        public static AchievementDef Def(AchievementId id)
        {
            for (int i = 0; i < Achievements.Length; i++)
                if (Achievements[i].id == id) return Achievements[i];
            return null;
        }

        public static string TierName(AchievementTier tier)
        {
            switch (tier)
            {
                case AchievementTier.Easy: return "ЛЁГКОЕ";
                case AchievementTier.Medium: return "СРЕДНЕЕ";
                default: return "СЛОЖНОЕ";
            }
        }

        public static bool IsUnlocked(AchievementId id)
        {
            return id == AchievementId.None || Unlocked.Contains(id);
        }

        /// <summary>Текущий прогресс достижения (current / target).</summary>
        public static void Progress(AchievementId id, out float current, out float target)
        {
            current = 0f;
            target = 1f;
            switch (id)
            {
                case AchievementId.Play15: current = PlaySeconds; target = 15f * 60f; break;
                case AchievementId.Play60: current = PlaySeconds; target = 60f * 60f; break;
                case AchievementId.Play180: current = PlaySeconds; target = 180f * 60f; break;
                case AchievementId.Kills25: current = Game.Kills; target = 25f; break;
                case AchievementId.Kills150: current = Game.Kills; target = 150f; break;
                case AchievementId.Kills500: current = Game.Kills; target = 500f; break;
                case AchievementId.Wave3: current = BestWave; target = 3f; break;
                case AchievementId.Wave6: current = BestWave; target = 6f; break;
                case AchievementId.Wave10: current = BestWave; target = 10f; break;
                case AchievementId.Boss1: current = BossKills; target = 1f; break;
                case AchievementId.Boss3: current = BossKills; target = 3f; break;
                case AchievementId.Boss10: current = BossKills; target = 10f; break;
                case AchievementId.Coins250: current = CoinsEarned; target = 250f; break;
                case AchievementId.Coins1500: current = CoinsEarned; target = 1500f; break;
                case AchievementId.Coins5000: current = CoinsEarned; target = 5000f; break;
            }
        }

        /// <summary>Короткая строка прогресса: «12 / 25» или «12:30 / 60:00».</summary>
        public static string ProgressText(AchievementId id)
        {
            Progress(id, out float cur, out float target);
            if (cur > target) cur = target;
            bool time = id == AchievementId.Play15 || id == AchievementId.Play60 || id == AchievementId.Play180;
            if (time)
                return FormatTime(cur) + " / " + FormatTime(target);
            return Mathf.FloorToInt(cur) + " / " + Mathf.RoundToInt(target);
        }

        public static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            int h = s / 3600;
            int m = (s % 3600) / 60;
            int sec = s % 60;
            if (h > 0) return h + ":" + m.ToString("00") + ":" + sec.ToString("00");
            return m.ToString("00") + ":" + sec.ToString("00");
        }

        public static void Tick(float dt)
        {
            if (dt > 0f && dt < 1f) PlaySeconds += dt;
            if (Game.Waves != null && Game.Waves.roundNumber > BestWave) BestWave = Game.Waves.roundNumber;

            for (int i = 0; i < Achievements.Length; i++)
            {
                AchievementDef def = Achievements[i];
                if (Unlocked.Contains(def.id)) continue;
                Progress(def.id, out float cur, out float target);
                if (cur + 0.0001f < target) continue;
                Unlocked.Add(def.id);
                int clothes = PlayerAppearance.CountUnlockedBy(def.id);
                Game.Message("ДОСТИЖЕНИЕ «" + def.title + "» (" + TierName(def.tier).ToLowerInvariant() + ")! " +
                             (clothes > 0 ? "Открыта одежда в гардеробе: " + clothes + " шт." : string.Empty));
            }
        }

        /// <summary>Запустить счётчик статистики на объекте (переживает перезапуск сцены).</summary>
        public static void Attach(GameObject host)
        {
            if (host == null) return;
            if (host.GetComponent<StatsTracker>() == null) host.AddComponent<StatsTracker>();
        }
    }

    /// <summary>Тикает статистику каждый кадр (пауза в меню не идёт в зачёт времени).</summary>
    public class StatsTracker : MonoBehaviour
    {
        private void Update()
        {
            GameStats.Tick(Time.deltaTime);
        }
    }
}
