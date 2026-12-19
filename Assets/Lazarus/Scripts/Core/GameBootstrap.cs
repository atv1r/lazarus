using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;

namespace Lazarus
{
    /// <summary>Простой сервис-локатор: все системы игры доступны отсюда.</summary>
    public static class Game
    {
        public static GameBootstrap Root;
        public static FirstPersonController Player;
        public static WeaponController Weapons;
        public static WaveDirector Waves;
        public static HUD Hud;
        public static WorldGenerator World;
        public static ZombieSpawner Spawner;
        public static EnvironmentCycle Environment;
        public static MaterialLibrary Materials;
        public static WorldTerrain Terrain;
        public static WorkbenchUI Workbench;
        public static RouletteUI Roulette;
        public static RvController Rv;
        public static RvUpgradeUI RvUi;
        public static ClothingUI Clothing;
        public static WeaponModShopUI ModShop;
        public static System.Random Rng;
        public static int Kills;
        public static int Score;
        public static int Scrap;
        public static int Coins;
        public static System.Collections.Generic.HashSet<string> OwnedSkins;

        public static float Rand(float min, float max) => min + (float)Rng.NextDouble() * (max - min);
        public static int RandInt(int minInclusive, int maxExclusive) => Rng.Next(minInclusive, maxExclusive);

        /// <summary>Монеты за попадания и убийства зомби — валюта кейса-рулетки.</summary>
        public static void AddCoins(int amount)
        {
            if (amount <= 0) return;
            Coins += amount;
            GameStats.CoinsEarned += amount;
            if (Hud != null) Hud.FlashCoinGain(amount);
        }

        public static void Message(string text)
        {
            if (Hud != null) Hud.Message(text);
        }
    }

    /// <summary>Точка входа. Весь мир и игрок создаются в Awake — сцена может быть почти пустой.</summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Мир")]
        public int worldSeed = 1337;
        public float worldSize = 760f;

        private void Awake()
        {
            Game.Root = this;
            Game.Rng = new System.Random(worldSeed);
            Game.Kills = 0;
            Game.Score = 0;
            Game.Scrap = 25; // стартовый набор на первый апгрейд у торговца
            Game.Coins = 0;
            WeaponSkins.ResetOwned(); // скины не выпадают случайно: только покупка у торговца в лагере
            GameStats.Reset();        // статистика и достижения — заново на каждый запуск
            PlayerAppearance.Reset(); // одежда: надетые по умолчанию вещи, покупки сбрасываются
            Game.Materials = new MaterialLibrary();

            Game.Environment = gameObject.AddComponent<EnvironmentCycle>();

            Game.World = gameObject.AddComponent<WorldGenerator>();
            Game.World.Build(worldSeed, worldSize);

            // Вырезаем лагерь из навигационной сетки: зомби не могут войти в безопасную зону.
            var campHoleGo = new GameObject("CampSafeZoneNavHole");
            float campY = Game.World.Ground(WorldLayout.Camp.x, WorldLayout.Camp.z);
            campHoleGo.transform.position = new Vector3(WorldLayout.Camp.x, campY, WorldLayout.Camp.z);
            var campHole = campHoleGo.AddComponent<NavMeshModifierVolume>();
            campHole.size = new Vector3(CampZone.NavHoleSize, 40f, CampZone.NavHoleSize);
            campHole.center = new Vector3(0f, 10f, 0f);
            campHole.area = 1;

            var surface = gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = ~0;
            surface.BuildNavMesh();

            Game.Spawner = gameObject.AddComponent<ZombieSpawner>();
            Game.Spawner.worldRadius = worldSize * 0.5f - 25f;

            Game.Waves = gameObject.AddComponent<WaveDirector>();

            Game.Hud = gameObject.AddComponent<HUD>();
            Game.Workbench = gameObject.AddComponent<WorkbenchUI>();
            Game.Roulette = gameObject.AddComponent<RouletteUI>();
            Game.RvUi = gameObject.AddComponent<RvUpgradeUI>();
            Game.Clothing = gameObject.AddComponent<ClothingUI>();
            Game.ModShop = gameObject.AddComponent<WeaponModShopUI>();
            ArmorShop.Reset();
            GameStats.Attach(gameObject);

            Game.Player = FirstPersonController.Create(Game.World.SpawnPoint, worldSize * 0.5f - 20f, WorldLayout.SpawnYaw);
            Game.Weapons = Game.Player.GetComponent<WeaponController>();

            // Кейс-рулетка появляется в начале игры в лагере, у костра, с золотым свечением.
            LootCase.SpawnInitial();
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Game.Message("LAZARUS: лагерь — безопасная зона. У дороги ждёт дом на колёсах, а в ангаре через дорогу механик ставит на него обвес. В лагере — торговец, гардероб-ателье и кейс-рулетка. Одежду открывают монеты и достижения.");
            Debug.Log("[Lazarus] Запущен: мир " + worldSize + "м, бесконечные раунды, лагерь-убежище, кейс-рулетка, лавка торговца, дом на колёсах и ангар готовы.");
        }

        private void Update()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame &&
                !WorkbenchUI.IsOpen && !RouletteUI.IsOpen && !RvUpgradeUI.IsOpen && !ClothingUI.IsOpen &&
                !WeaponModShopUI.IsOpen &&
                WorkbenchUI.ClosedFrame != Time.frameCount && RvUpgradeUI.ClosedFrame != Time.frameCount &&
                ClothingUI.ClosedFrame != Time.frameCount && WeaponModShopUI.ClosedFrame != Time.frameCount)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}
