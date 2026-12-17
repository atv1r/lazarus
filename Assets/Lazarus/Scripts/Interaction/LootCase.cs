using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Кейс-рулетка: стоит в случайном месте мира, продаёт прокрут случайного оружия за монеты.
    /// Цена и шансы редких призов растут с раундом. Если выпадает ДЖОКЕР — кейс исчезает
    /// и появляется у стены случайного дома (не на дороге).
    /// </summary>
    public class LootCase : MonoBehaviour, IInteractable
    {
        public const int BasePrice = 1500;
        public const int PricePerRound = 300;

        private static LootCase instance;

        private Transform model;
        private Transform wheel;
        private Light glow;
        private float phase;

        public static LootCase Instance => instance;

        public static int PriceForRound(int round)
        {
            round = Mathf.Max(1, round);
            return BasePrice + (round - 1) * PricePerRound;
        }

        public static int CurrentPrice => PriceForRound(Game.Waves != null ? Game.Waves.roundNumber : 1);

        public string Prompt
        {
            get
            {
                int price = CurrentPrice;
                if (Game.Coins >= price)
                    return "[E] Крутить рулетку кейса — " + price + " монет";
                return "Кейс-рулетка: нужно " + price + " монет (есть " + Game.Coins + ")";
            }
        }

        public Vector3 InteractPosition => transform.position + Vector3.up * 0.65f;

        private void OnEnable()
        {
            instance = this;
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
            if (instance == this) instance = null;
        }

        private void Start()
        {
            phase = Random.Range(0f, 6f);
        }

        public void Interact()
        {
            if (RouletteUI.IsOpen || Game.Roulette == null) return;

            int round = Game.Waves != null ? Mathf.Max(1, Game.Waves.roundNumber) : 1;
            int price = PriceForRound(round);
            if (Game.Coins < price)
            {
                Game.Message("Не хватает монет: нужно " + price + ", есть " + Game.Coins +
                             ". Попадание даёт +10, убийство зомби +100.");
                return;
            }

            Game.Coins -= price;
            RoulettePrize prize = Roll(round);
            Game.Roulette.BeginSpin(prize, round, price, () => OnSpinFinished(prize));
        }

        private void OnSpinFinished(RoulettePrize prize)
        {
            if (this == null) return;

            Vector3 drop = transform.position + transform.forward * 1.6f;
            if (Game.World != null) drop.y = Game.World.Ground(drop.x, drop.z) + 0.02f;
            WeaponPickup.Create(drop, prize.def);

            if (prize.joker)
            {
                Game.Message("ДЖОКЕР! Выпало легендарное оружие: " + prize.def.displayName +
                             ". Кейс исчез и появился у стены другого дома!");
                Relocate();
            }
            else
            {
                Game.Message("Рулетка: [" + WeaponDatabase.RarityName(prize.rarity) + "] " +
                             prize.def.displayName + " — забери оружие перед кейсом.");
            }
        }

        public void Relocate()
        {
            if (Game.World != null && Game.World.RandomHouseWallPoint(out Vector3 point, out float yaw))
            {
                transform.position = point;
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                Effects.Impact(point + Vector3.up * 0.9f, Vector3.up, new Color(1f, 0.82f, 0.35f));
                return;
            }

            if (Game.World != null)
            {
                transform.position = Game.World.RandomLootPoint();
                transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            }
        }

        /// <summary>Смещение первого кейса относительно центра лагеря: слева от тропы, рядом с костром и спавном.</summary>
        public static readonly Vector3 CampSpawnOffset = new Vector3(-3.45f, 0f, 3.15f);

        public static void SpawnInitial()
        {
            if (instance != null || Game.World == null) return;

            // Первый кейс всегда ждёт игрока в лагере — рядом с костром и точкой спавна.
            Vector3 point = WorldLayout.Camp + CampSpawnOffset;
            point.y = Game.World.Ground(point.x, point.z) + 0.02f;

            // Разворачиваем кейс передней панелью (рулеткой и экраном) к игроку на спавне.
            Vector3 toSpawn = WorldLayout.Spawn - point;
            toSpawn.y = 0f;
            float yaw = toSpawn.sqrMagnitude > 0.01f
                ? Mathf.Atan2(toSpawn.x, toSpawn.z) * Mathf.Rad2Deg
                : 0f;

            var go = new GameObject("LootCase");
            go.transform.position = point;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            go.AddComponent<LootCase>();
        }

        // ------------------------------------------------------------------
        //  Шансы рулетки
        // ------------------------------------------------------------------

        /// <summary>Розыгрыш приза для указанного раунда: чем выше раунд, тем выше шансы редкого и джокера.</summary>
        public static RoulettePrize Roll(int round)
        {
            round = Mathf.Max(1, round);
            float t = Mathf.Clamp01((round - 1) / 24f);
            float e = Mathf.SmoothStep(0f, 1f, t);

            float common = Mathf.Lerp(44f, 8f, e);
            float uncommon = Mathf.Lerp(30f, 20f, e);
            float rare = Mathf.Lerp(17f, 27f, e);
            float epic = Mathf.Lerp(7f, 24f, e);
            float legendary = Mathf.Lerp(1.4f, 13f, e);
            float joker = Mathf.Lerp(0.35f, 8f, e);
            float total = common + uncommon + rare + epic + legendary + joker;

            float roll = Next01() * total;
            if (roll < common) return Pick(Rarity.Common);
            roll -= common;
            if (roll < uncommon) return Pick(Rarity.Uncommon);
            roll -= uncommon;
            if (roll < rare) return Pick(Rarity.Rare);
            roll -= rare;
            if (roll < epic) return Pick(Rarity.Epic);
            roll -= epic;
            if (roll < legendary) return Pick(Rarity.Legendary);

            // ДЖОКЕР: легендарное оружие + переезд кейса к случайному дому.
            return new RoulettePrize
            {
                joker = true,
                rarity = Rarity.Legendary,
                def = WeaponDatabase.RandomOfRarity(Rarity.Legendary)
            };
        }

        private static RoulettePrize Pick(Rarity rarity)
        {
            return new RoulettePrize
            {
                joker = false,
                rarity = rarity,
                def = WeaponDatabase.RandomOfRarity(rarity)
            };
        }

        private static float Next01()
        {
            return Game.Rng != null ? (float)Game.Rng.NextDouble() : Random.value;
        }

        // ------------------------------------------------------------------
        //  Визуал кейса
        // ------------------------------------------------------------------

        private void Awake()
        {
            var box = gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 0.4f, 0f);
            box.size = new Vector3(1.22f, 0.8f, 0.8f);
            BuildVisual();
        }

        private void BuildVisual()
        {
            model = new GameObject("Model").transform;
            model.SetParent(transform, false);

            Material body = Game.Materials.SkinMat("lootcase_body", new Color(0.11f, 0.14f, 0.16f), null, 0.55f, 0.5f);
            Material lid = Game.Materials.SkinMat("lootcase_lid", new Color(0.16f, 0.2f, 0.2f), null, 0.5f, 0.45f);
            Material trim = Game.Materials.SkinMat("lootcase_trim", new Color(0.1f, 0.1f, 0.11f), null, 0.7f, 0.4f);
            Material gold = Game.Materials.SkinMat("lootcase_gold", new Color(0.95f, 0.72f, 0.22f), null, 0.9f, 0.82f);
            Material glowGold = Game.Materials.SkinMat("lootcase_glow", new Color(1f, 0.78f, 0.3f), null, 0f, 0f, true);
            Material glowCyan = Game.Materials.GlowCyan;
            Material wheelRed = Game.Materials.SkinMat("lootcase_red", new Color(0.72f, 0.12f, 0.12f), null, 0.15f, 0.35f);
            Material wheelBlack = Game.Materials.SkinMat("lootcase_black", new Color(0.05f, 0.05f, 0.06f), null, 0.2f, 0.3f);
            Material wheelGreen = Game.Materials.SkinMat("lootcase_green", new Color(0.12f, 0.5f, 0.24f), null, 0.15f, 0.35f);

            // Корпус, крышка, металлические полосы и ножки.
            Part(PrimitiveType.Cube, "Body", new Vector3(0f, 0.33f, 0f), new Vector3(1.16f, 0.58f, 0.72f), Vector3.zero, body, model);
            Part(PrimitiveType.Cube, "Lid", new Vector3(0f, 0.68f, 0f), new Vector3(1.22f, 0.14f, 0.78f), Vector3.zero, lid, model);
            Part(PrimitiveType.Cube, "LidTrim", new Vector3(0f, 0.612f, 0f), new Vector3(1.24f, 0.035f, 0.8f), Vector3.zero, gold, model);
            Part(PrimitiveType.Cube, "SkidL", new Vector3(-0.42f, 0.02f, 0f), new Vector3(0.16f, 0.05f, 0.76f), Vector3.zero, trim, model);
            Part(PrimitiveType.Cube, "SkidR", new Vector3(0.42f, 0.02f, 0f), new Vector3(0.16f, 0.05f, 0.76f), Vector3.zero, trim, model);

            // Уголки и заклёпки.
            for (int sx = -1; sx <= 1; sx += 2)
            {
                Part(PrimitiveType.Cube, "StrapFront" + sx, new Vector3(sx * 0.4f, 0.33f, 0.366f),
                    new Vector3(0.07f, 0.58f, 0.02f), Vector3.zero, gold, model);
                Part(PrimitiveType.Cube, "StrapBack" + sx, new Vector3(sx * 0.4f, 0.33f, -0.366f),
                    new Vector3(0.07f, 0.58f, 0.02f), Vector3.zero, trim, model);
                for (int sy = 0; sy < 2; sy++)
                {
                    float y = 0.12f + sy * 0.42f;
                    Part(PrimitiveType.Cube, "CornerF" + sx + sy, new Vector3(sx * 0.565f, y, 0.36f),
                        new Vector3(0.075f, 0.075f, 0.03f), Vector3.zero, trim, model);
                    Part(PrimitiveType.Cube, "CornerB" + sx + sy, new Vector3(sx * 0.565f, y, -0.36f),
                        new Vector3(0.075f, 0.075f, 0.03f), Vector3.zero, trim, model);
                }
                Part(PrimitiveType.Cube, "Handle" + sx, new Vector3(sx * 0.6f, 0.42f, 0f),
                    new Vector3(0.05f, 0.1f, 0.28f), Vector3.zero, trim, model);
            }

            // Передняя панель: экран, индикатор и защёлки.
            Part(PrimitiveType.Cube, "FrontPanel", new Vector3(0f, 0.42f, 0.364f), new Vector3(0.62f, 0.22f, 0.02f),
                Vector3.zero, trim, model);
            Part(PrimitiveType.Cube, "FrontScreen", new Vector3(0f, 0.44f, 0.378f), new Vector3(0.46f, 0.07f, 0.01f),
                Vector3.zero, glowGold, model);
            Part(PrimitiveType.Cube, "FrontStatusA", new Vector3(-0.2f, 0.365f, 0.378f), new Vector3(0.08f, 0.028f, 0.01f),
                Vector3.zero, glowCyan, model);
            Part(PrimitiveType.Cube, "FrontStatusB", new Vector3(0.2f, 0.365f, 0.378f), new Vector3(0.08f, 0.028f, 0.01f),
                Vector3.zero, glowCyan, model);
            Part(PrimitiveType.Cube, "LatchFront", new Vector3(0f, 0.6f, 0.395f), new Vector3(0.16f, 0.075f, 0.035f),
                Vector3.zero, gold, model);
            Part(PrimitiveType.Cube, "LatchBack", new Vector3(0f, 0.6f, -0.395f), new Vector3(0.16f, 0.075f, 0.035f),
                Vector3.zero, gold, model);

            // Рулетка на крышке.
            var wheelGo = new GameObject("Wheel");
            wheel = wheelGo.transform;
            wheel.SetParent(model, false);
            wheel.localPosition = new Vector3(0f, 0.75f, 0f);

            Part(PrimitiveType.Cylinder, "WheelRim", new Vector3(0f, 0.02f, 0f), new Vector3(0.62f, 0.03f, 0.62f),
                Vector3.zero, gold, wheel);
            Part(PrimitiveType.Cylinder, "WheelBase", new Vector3(0f, 0.05f, 0f), new Vector3(0.54f, 0.02f, 0.54f),
                Vector3.zero, wheelBlack, wheel);

            const int wedges = 12;
            for (int i = 0; i < wedges; i++)
            {
                float angle = i * (360f / wedges);
                float rad = angle * Mathf.Deg2Rad;
                Material wedgeMat = i % 6 == 0 ? wheelGreen : (i % 2 == 0 ? wheelRed : wheelBlack);
                var pos = new Vector3(Mathf.Sin(rad) * 0.155f, 0.072f, Mathf.Cos(rad) * 0.155f);
                Part(PrimitiveType.Cube, "Wedge" + i, pos, new Vector3(0.062f, 0.012f, 0.2f),
                    new Vector3(0f, angle, 0f), wedgeMat, wheel);
            }

            Part(PrimitiveType.Sphere, "WheelHub", new Vector3(0f, 0.085f, 0f), new Vector3(0.1f, 0.05f, 0.1f),
                Vector3.zero, gold, wheel);
            Part(PrimitiveType.Sphere, "WheelHubGlow", new Vector3(0f, 0.115f, 0f), new Vector3(0.045f, 0.03f, 0.045f),
                Vector3.zero, glowGold, wheel);

            // Стрелка-указатель на крышке (не вращается вместе с колесом).
            Part(PrimitiveType.Cube, "Pointer", new Vector3(0f, 0.835f, 0.3f), new Vector3(0.055f, 0.03f, 0.12f),
                new Vector3(18f, 0f, 0f), gold, model);
            Part(PrimitiveType.Sphere, "PointerTip", new Vector3(0f, 0.8f, 0.215f), new Vector3(0.045f, 0.045f, 0.045f),
                Vector3.zero, glowCyan, model);

            // Золотая подсветка-ореол: светящееся кольцо у основания и мягкий жёлтый свет, видимый ночью.
            Part(PrimitiveType.Cylinder, "GlowRing", new Vector3(0f, 0.025f, 0f), new Vector3(1.7f, 0.012f, 1.25f),
                Vector3.zero, glowGold, model);
            Part(PrimitiveType.Cylinder, "GlowRingCore", new Vector3(0f, 0.032f, 0f), new Vector3(1.25f, 0.012f, 0.86f),
                Vector3.zero, glowGold, model);

            var lightGo = new GameObject("Glow");
            lightGo.transform.SetParent(model, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.55f, 0.3f);
            glow = lightGo.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.8f, 0.32f);
            glow.intensity = 2.2f;
            glow.range = 9.5f;
            glow.shadows = LightShadows.None;

            // Второй источник ниже — жёлтая подсветка передней панели и пола вокруг кейса.
            var panelLightGo = new GameObject("GlowPanel");
            panelLightGo.transform.SetParent(model, false);
            panelLightGo.transform.localPosition = new Vector3(0f, 0.55f, 0.8f);
            var panelLight = panelLightGo.AddComponent<Light>();
            panelLight.type = LightType.Point;
            panelLight.color = new Color(1f, 0.72f, 0.22f);
            panelLight.intensity = 1.1f;
            panelLight.range = 5.5f;
            panelLight.shadows = LightShadows.None;
        }

        private void Update()
        {
            if (wheel != null) wheel.localRotation = Quaternion.Euler(0f, Time.time * 52f, 0f);
            if (glow != null) glow.intensity = 2.1f + Mathf.Sin(Time.time * 3.1f + phase) * 0.45f;
        }

        private static void Part(PrimitiveType type, string name, Vector3 position, Vector3 scale,
            Vector3 euler, Material material, Transform parent)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
