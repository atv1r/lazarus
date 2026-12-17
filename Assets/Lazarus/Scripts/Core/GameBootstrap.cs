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
        public static System.Random Rng;
        public static int Kills;
        public static int Score;
        public static int Scrap;

        public static float Rand(float min, float max) => min + (float)Rng.NextDouble() * (max - min);
        public static int RandInt(int minInclusive, int maxExclusive) => Rng.Next(minInclusive, maxExclusive);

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

        [Header("Волны")]
        public float firstPreparationSeconds = 40f;
        public float betweenWavesSeconds = 45f;
        public int baseWaveKills = 8;

        private void Awake()
        {
            Game.Root = this;
            Game.Rng = new System.Random(worldSeed);
            Game.Kills = 0;
            Game.Score = 0;
            Game.Scrap = 25; // стартовый набор на первый апгрейд у верстака
            Game.Materials = new MaterialLibrary();

            Game.Environment = gameObject.AddComponent<EnvironmentCycle>();

            Game.World = gameObject.AddComponent<WorldGenerator>();
            Game.World.Build(worldSeed, worldSize);

            var surface = gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = ~0;
            surface.BuildNavMesh();

            Game.Spawner = gameObject.AddComponent<ZombieSpawner>();
            Game.Spawner.worldRadius = worldSize * 0.5f - 25f;

            Game.Waves = gameObject.AddComponent<WaveDirector>();
            Game.Waves.firstPreparationSeconds = firstPreparationSeconds;
            Game.Waves.betweenWavesSeconds = betweenWavesSeconds;
            Game.Waves.baseWaveKills = baseWaveKills;

            Game.Hud = gameObject.AddComponent<HUD>();
            Game.Workbench = gameObject.AddComponent<WorkbenchUI>();

            Game.Player = FirstPersonController.Create(Game.World.SpawnPoint, worldSize * 0.5f - 20f, WorldLayout.SpawnYaw);
            Game.Weapons = Game.Player.GetComponent<WeaponController>();
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Game.Message("LAZARUS: выживи. Оружие не покупается — ищи его в домах, полях и на тропинках.");
            Debug.Log("[Lazarus] Прототип запущен: мир " + worldSize + "м, лут и волны готовы.");
        }

        private void Update()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame &&
                !WorkbenchUI.IsOpen && WorkbenchUI.ClosedFrame != Time.frameCount)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}
