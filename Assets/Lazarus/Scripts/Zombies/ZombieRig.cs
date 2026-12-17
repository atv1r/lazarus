using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Блочная модель зомби в духе первой версии, но прокачанная: детализированная одежда, раны,
    /// мутации по типу и раунду, процедурная походка, слабое жёлтое свечение глаз и регдолл.
    /// Поверх мяса лежат «слои плоти»: при попадании в голову, грудь, живот, руки или ноги
    /// кусок плоти отваливается (улетает с кровью), а под ним видны кости и кровавая плоть.
    /// </summary>
    public class ZombieRig : MonoBehaviour
    {
        private const float LieSeconds = 2.9f;
        private const float SinkSeconds = 1.15f;
        private const float SinkDepth = 1.05f;

        private Transform hips, spine, chest, neck, head;
        private Transform shoulderL, shoulderR, elbowL, elbowR;
        private Transform hipL, hipR, kneeL, kneeR;

        private ZombieKind kind;
        private int tier;
        private float scaleFactor = 1f;
        private bool crawler;

        private float hunch = 12f;
        private float timeSeed;
        private float gait;
        private float walkPhase;
        private float attack;
        private float twitch;
        private float twitchTimer = 1.5f;
        private float limpL = 1f, limpR = 1f;
        private float baseRaiseL, baseRaiseR, baseElbowL, baseElbowR, outL, outR;
        private float strideScale = 1f;
        private float swayScale = 1f;
        private float cadence = 1f;
        private float wobble;
        private bool heavy;

        private Light eyeLight;
        private float eyeBaseIntensity = 0.36f;
        private bool nearPlayer = true;

        private float flinch;
        private float flinchPitch;
        private float flinchRoll;

        // --- гор: отваливающиеся куски плоти и обнажающиеся кости ---
        private class FleshCover
        {
            public GameObject go;
            public bool removed;
            public GameObject[] reveals;
            public List<GameObject> extras;
        }

        private class GoreZone
        {
            public Transform node;
            public Vector3 localCenter;
            public float fraction;
            public float threshold = 15f;
            public float accum;
            public readonly List<FleshCover> covers = new List<FleshCover>();

            public bool HasCovers
            {
                get
                {
                    for (int i = 0; i < covers.Count; i++)
                        if (!covers[i].removed && covers[i].go != null) return true;
                    return false;
                }
            }
        }

        private readonly List<GoreZone> zones = new List<GoreZone>();
        private GoreZone armZoneL, armZoneR, thighZoneL, thighZoneR, shinZoneL, shinZoneR;
        private bool thresholdsReady;
        private int splatCount;
        public float maxHp = 90f;

        private readonly List<Rigidbody> bodies = new List<Rigidbody>();
        private readonly List<Vector3> freezePos = new List<Vector3>();
        private bool ragdoll;
        private float ragdollTime;

        public bool IsRagdoll => ragdoll;
        public float Height => 1.84f * scaleFactor;

        public Vector3 HeadPosition
        {
            get
            {
                if (head != null) return head.position + head.forward * 0.14f;
                return transform.position + Vector3.up * 1.5f * Mathf.Max(1f, scaleFactor);
            }
        }

        public static ZombieRig Create(Transform zombieRoot, int seed, ZombieKind kind, int tier, float scale, float bulk)
        {
            var go = new GameObject("Rig");
            go.transform.SetParent(zombieRoot, false);
            go.transform.localScale = Vector3.one * Mathf.Max(0.45f, scale);
            var rig = go.AddComponent<ZombieRig>();
            rig.kind = kind;
            rig.tier = Mathf.Clamp(tier, 0, 3);
            rig.scaleFactor = Mathf.Max(0.45f, scale);
            rig.crawler = kind == ZombieKind.Crawler;
            rig.Build(seed, Mathf.Max(0.7f, bulk));
            return rig;
        }

        public void SetNearPlayer(bool near)
        {
            nearPlayer = near;
            if (eyeLight != null)
                eyeLight.enabled = !ragdoll && (nearPlayer || kind == ZombieKind.Boss);
        }

        // ------------------------------------------------------------------
        //  Сборка модели
        // ------------------------------------------------------------------

        private void Build(int seed, float bulkScale)
        {
            var rng = new System.Random(seed);
            MaterialLibrary m = Game.Materials;
            bool armored = kind == ZombieKind.Armored;
            bool boss = kind == ZombieKind.Boss;

            int lookTier = Mathf.Max(tier, crawler ? 1 : 0);
            if (boss) lookTier = 3;
            if (kind == ZombieKind.Bloater || kind == ZombieKind.Spitter) lookTier = Mathf.Max(lookTier, 2);

            int tone = boss ? 1 : rng.Next(0, 5);
            int shirtIdx = rng.Next(0, 6);
            int pantsIdx = rng.Next(0, 4);
            int shoeIdx = rng.Next(0, 2);
            int hairIdx = rng.Next(0, 3);
            float bulk = bulkScale * (0.94f + (float)rng.NextDouble() * 0.12f);

            Material skin = m.ZombieSkinForTier(tone, lookTier);
            Material skinDark = m.ZombieSkinShadeForTier(tone, lookTier);
            Material shirt = m.ZombieShirtForTier(shirtIdx, lookTier);
            Material pants = m.ZombiePantsForTier(pantsIdx, lookTier);
            Material shoe = m.ZombieShoe(shoeIdx);
            Material hair = m.ZombieHair(hairIdx);
            Material blood = m.Blood;
            Material wound = m.ZombieWound;
            Material muscle = m.ZombieMuscle;
            Material bone = m.ZombieBone;
            Material cavity = m.ZombieMouth;
            Material eyeMat = m.ZombieEye;
            Material pus = m.ZombiePus;
            Material armor = m.ZombieArmorPlate;
            Material trim = m.ZombieArmorTrim;
            Material belt = m.ZombieBelt;

            ConfigureGait(rng);

            // --- скелет ---
            hips = Node("Hips", transform, new Vector3(0f, 0.955f, 0f));
            spine = Node("Spine", hips, new Vector3(0f, 0.08f, 0f));
            chest = Node("Chest", spine, new Vector3(0f, 0.20f, 0f));
            neck = Node("Neck", chest, new Vector3(0f, 0.285f, 0f));
            head = Node("Head", neck, new Vector3(0f, 0.085f, 0.015f));
            shoulderL = Node("ShoulderL", chest, new Vector3(-0.245f * bulk, 0.245f, 0f));
            shoulderR = Node("ShoulderR", chest, new Vector3(0.245f * bulk, 0.245f, 0f));
            elbowL = Node("ElbowL", shoulderL, new Vector3(0f, -0.30f, 0f));
            elbowR = Node("ElbowR", shoulderR, new Vector3(0f, -0.30f, 0f));
            hipL = Node("HipL", hips, new Vector3(-0.105f * bulk, -0.05f, 0f));
            hipR = Node("HipR", hips, new Vector3(0.105f * bulk, -0.05f, 0f));
            kneeL = Node("KneeL", hipL, new Vector3(0f, -0.43f, 0f));
            kneeR = Node("KneeR", hipR, new Vector3(0f, -0.43f, 0f));

            // Коллайдеры на узлах: по ним стреляют, они же работают в регдолле.
            // Размеры подобраны по реальной геометрии частей тела (с учётом bulk), чтобы
            // попадание засчитывалось по всей фигуре: макушка/челюсть, плечи, кисти, пальцы и стопы.
            BoxCol(hips, new Vector3(0f, -0.02f, 0f), new Vector3(0.38f * bulk + 0.04f, 0.25f, 0.28f * bulk + 0.03f));
            BoxCol(spine, new Vector3(0f, 0.105f, 0f), new Vector3(0.30f * bulk + 0.08f, 0.24f, 0.22f * bulk + 0.05f));
            BoxCol(chest, new Vector3(0f, 0.155f, 0f), new Vector3(0.40f * bulk + 0.10f, 0.35f, 0.25f * bulk + 0.06f));
            BoxCol(neck, new Vector3(0f, 0.045f, 0.008f), new Vector3(0.16f, 0.14f, 0.16f));
            // Имя объекта Head важно для регистрации хедшота в WeaponController.
            var headCol = head.gameObject.AddComponent<SphereCollider>();
            headCol.center = new Vector3(0f, 0.14f, 0.015f);
            headCol.radius = 0.16f;
            BoxCol(shoulderL, new Vector3(0f, -0.125f, 0f), new Vector3(0.17f * bulk + 0.02f, 0.41f, 0.18f * bulk + 0.02f));
            BoxCol(shoulderR, new Vector3(0f, -0.125f, 0f), new Vector3(0.17f * bulk + 0.02f, 0.41f, 0.18f * bulk + 0.02f));
            BoxCol(elbowL, new Vector3(0f, -0.255f, 0.02f), new Vector3(0.13f * bulk + 0.03f, 0.55f, 0.16f * bulk + 0.08f));
            BoxCol(elbowR, new Vector3(0f, -0.255f, 0.02f), new Vector3(0.13f * bulk + 0.03f, 0.55f, 0.16f * bulk + 0.08f));
            BoxCol(hipL, new Vector3(0f, -0.19f, 0f), new Vector3(0.17f * bulk + 0.08f, 0.52f, 0.19f * bulk + 0.08f));
            BoxCol(hipR, new Vector3(0f, -0.19f, 0f), new Vector3(0.17f * bulk + 0.08f, 0.52f, 0.19f * bulk + 0.08f));
            BoxCol(kneeL, new Vector3(0f, -0.215f, 0.04f), new Vector3(0.15f * bulk + 0.04f, 0.54f, 0.22f * bulk + 0.22f));
            BoxCol(kneeR, new Vector3(0f, -0.215f, 0.04f), new Vector3(0.15f * bulk + 0.04f, 0.54f, 0.22f * bulk + 0.22f));

            // --- таз и пояс ---
            Prim(hips, PrimitiveType.Cube, "Pelvis", new Vector3(0f, -0.025f, 0f),
                new Vector3(0.335f * bulk, 0.20f, 0.235f * bulk), pants);
            Prim(hips, PrimitiveType.Cube, "Belt", new Vector3(0f, 0.08f, 0f),
                new Vector3(0.355f * bulk, 0.05f, 0.255f * bulk), belt);
            Prim(hips, PrimitiveType.Cube, "Buckle", new Vector3(0f, 0.08f, 0.13f * bulk),
                new Vector3(0.05f, 0.045f, 0.02f), m.DarkMetal);
            Prim(hips, PrimitiveType.Cube, "BeltPouch", new Vector3(0.19f * bulk, -0.03f, 0.02f),
                new Vector3(0.06f, 0.12f, 0.11f), belt, 0f, 0f, -4f);

            // ====================== ГОЛОВА ======================
            GoreZone zHead = Zone(head, new Vector3(0f, 0.125f, 0f), 0.20f);

            // Череп-ядро (виден, когда снесёт кожу/шлем) и лицо поверх него.
            Prim(head, PrimitiveType.Cube, "SkullCore", new Vector3(0f, 0.125f, 0f),
                new Vector3(0.185f, 0.205f, 0.195f), bone);
            Prim(head, PrimitiveType.Cube, "FacePlate", new Vector3(0f, 0.125f, 0.086f),
                new Vector3(0.205f, 0.21f, 0.06f), skin);
            Prim(head, PrimitiveType.Cube, "Jaw", new Vector3(0f, 0.048f, 0.055f),
                new Vector3(0.15f, 0.075f, 0.145f), skinDark, 6f, 0f, 0f);
            float jawOpen = kind == ZombieKind.Spitter ? 0.014f : (kind == ZombieKind.Runner ? 0.008f : 0f);
            Prim(head, PrimitiveType.Cube, "MouthCavity", new Vector3(0f, 0.076f, 0.118f),
                new Vector3(0.105f, 0.062f + jawOpen, 0.045f), cavity, -4f, 0f, 0f);
            Prim(head, PrimitiveType.Cube, "TeethUpper", new Vector3(0f, 0.103f, 0.14f),
                new Vector3(0.092f, 0.018f, 0.02f), bone);
            Prim(head, PrimitiveType.Cube, "TeethLower", new Vector3(0f, 0.059f - jawOpen, 0.133f),
                new Vector3(0.082f, 0.016f, 0.02f), bone);
            Prim(head, PrimitiveType.Cube, "Brow", new Vector3(0f, 0.174f, 0.116f),
                new Vector3(0.19f, 0.036f, 0.055f), skinDark, -14f, 0f, 0f);
            Prim(head, PrimitiveType.Cube, "Nose", new Vector3(0f, 0.12f, 0.125f),
                new Vector3(0.042f, 0.075f, 0.055f), skinDark, 20f, 0f, 0f);
            Prim(head, PrimitiveType.Cube, "CheekL", new Vector3(-0.073f, 0.10f, 0.098f),
                new Vector3(0.052f, 0.06f, 0.06f), skin, 0f, 18f, 0f);
            Prim(head, PrimitiveType.Cube, "CheekR", new Vector3(0.073f, 0.10f, 0.098f),
                new Vector3(0.052f, 0.06f, 0.06f), skin, 0f, -18f, 0f);
            Prim(head, PrimitiveType.Sphere, "SocketL", new Vector3(-0.05f, 0.142f, 0.112f),
                new Vector3(0.074f, 0.056f, 0.046f), cavity);
            Prim(head, PrimitiveType.Sphere, "SocketR", new Vector3(0.05f, 0.142f, 0.112f),
                new Vector3(0.074f, 0.056f, 0.046f), cavity);

            // Светящиеся жёлтые глаза: матово-жёлтые сферы + мягкая подсветка.
            float eyeSize = boss ? 0.048f : 0.042f;
            Prim(head, PrimitiveType.Sphere, "EyeL", new Vector3(-0.05f, 0.142f, 0.131f),
                new Vector3(eyeSize, eyeSize * 0.84f, eyeSize * 0.7f), eyeMat);
            Prim(head, PrimitiveType.Sphere, "EyeR", new Vector3(0.05f, 0.142f, 0.131f),
                new Vector3(eyeSize, eyeSize * 0.84f, eyeSize * 0.7f), eyeMat);

            Prim(head, PrimitiveType.Cube, "MouthBlood", new Vector3(0.022f, 0.05f, 0.126f),
                new Vector3(0.05f, 0.055f, 0.014f), blood, 0f, 0f, 15f);
            if (lookTier >= 1 || rng.NextDouble() < 0.4)
                Prim(head, PrimitiveType.Cube, "HeadWound", new Vector3(-0.068f, 0.19f, 0.119f),
                    new Vector3(0.05f, 0.03f, 0.012f), wound, 0f, 0f, 25f);
            if (kind == ZombieKind.Spitter)
                Prim(head, PrimitiveType.Cube, "AcidDrool", new Vector3(0f, 0.024f, 0.122f),
                    new Vector3(0.055f, 0.06f, 0.04f), pus);

            // Съёмные слои головы: скальп/шлем, бока и затылок. Под ними — белый череп.
            Material scalpMat = armored ? armor : skin;
            FleshCover cTop = Cover(zHead, Prim(head, PrimitiveType.Cube, "Scalp",
                new Vector3(0f, 0.205f, -0.01f), new Vector3(0.225f, 0.075f, 0.235f), scalpMat));
            if (armored)
            {
                Attach(cTop, Prim(head, PrimitiveType.Cube, "HelmetVisor", new Vector3(0f, 0.2f, 0.122f),
                    new Vector3(0.21f, 0.036f, 0.045f), armor));
            }
            else if (lookTier <= 1 && rng.NextDouble() < 0.66)
            {
                Attach(cTop, Prim(head, PrimitiveType.Cube, "Hair", new Vector3(0f, 0.252f, -0.012f),
                    new Vector3(0.232f, 0.055f, 0.242f), hair));
            }
            else if (lookTier == 2 && rng.NextDouble() < 0.35)
            {
                Attach(cTop, Prim(head, PrimitiveType.Cube, "HairTuft", new Vector3(0.04f, 0.252f, -0.02f),
                    new Vector3(0.12f, 0.05f, 0.14f), hair));
            }

            for (int s = -1; s <= 1; s += 2)
            {
                FleshCover cSide = Cover(zHead, Prim(head, PrimitiveType.Cube, s < 0 ? "ScalpL" : "ScalpR",
                    new Vector3(s * 0.115f, 0.125f, -0.01f), new Vector3(0.045f, 0.205f, 0.235f), skin));
                if (armored)
                {
                    Attach(cSide, Prim(head, PrimitiveType.Cube, s < 0 ? "CheekGuardL" : "CheekGuardR",
                        new Vector3(s * 0.128f, 0.11f, 0.07f), new Vector3(0.034f, 0.11f, 0.085f), armor));
                }
                else
                {
                    Attach(cSide, Prim(head, PrimitiveType.Cube, s < 0 ? "EarL" : "EarR",
                        new Vector3(s * 0.152f, 0.135f, 0.005f), new Vector3(0.03f, 0.065f, 0.048f), skinDark));
                }
            }
            Cover(zHead, Prim(head, PrimitiveType.Cube, "ScalpBack", new Vector3(0f, 0.125f, -0.12f),
                new Vector3(0.225f, 0.205f, 0.045f), skin));

            if (boss)
            {
                Cone(head, "HornL", new Vector3(-0.085f, 0.215f, 0f), 0.045f, 0.27f, bone, 10f, 0f, 38f);
                Cone(head, "HornR", new Vector3(0.085f, 0.215f, 0f), 0.045f, 0.27f, bone, 10f, 0f, -38f);
            }

            // Мягкое жёлтое свечение около глаз (не слепит, заметно в темноте).
            var glowGo = new GameObject("EyeGlow");
            glowGo.transform.SetParent(head, false);
            glowGo.transform.localPosition = new Vector3(0f, 0.15f, 0.22f);
            eyeLight = glowGo.AddComponent<Light>();
            eyeLight.type = LightType.Point;
            eyeLight.color = new Color(1f, 0.74f, 0.26f);
            eyeBaseIntensity = boss ? 0.85f : 0.36f;
            eyeLight.intensity = eyeBaseIntensity;
            eyeLight.range = boss ? 2.2f * scaleFactor + 1.2f : 2.1f;
            eyeLight.shadows = LightShadows.None;
            eyeLight.enabled = true;

            // ====================== ШЕЯ ======================
            Prim(neck, PrimitiveType.Cube, "NeckMesh", new Vector3(0f, 0.035f, 0.006f),
                new Vector3(0.105f, 0.11f, 0.105f), skinDark);
            if (kind == ZombieKind.Spitter)
            {
                Prim(neck, PrimitiveType.Sphere, "ThroatSac", new Vector3(0f, 0.02f, 0.06f),
                    new Vector3(0.17f, 0.15f, 0.15f), pus);
                Prim(neck, PrimitiveType.Cube, "ThroatVein", new Vector3(-0.04f, 0.02f, 0.105f),
                    new Vector3(0.035f, 0.1f, 0.035f), skinDark);
            }

            // ====================== ГРУДЬ ======================
            GoreZone zChest = Zone(chest, new Vector3(0f, 0.135f, 0f), 0.16f);
            Prim(chest, PrimitiveType.Cube, "ChestCore", new Vector3(0f, 0.135f, 0f),
                new Vector3(0.385f * bulk, 0.275f, 0.19f * bulk), muscle);
            Prim(chest, PrimitiveType.Cube, "ChestCavity", new Vector3(0f, 0.135f, 0.07f * bulk),
                new Vector3(0.24f * bulk, 0.19f, 0.06f), cavity);
            Prim(chest, PrimitiveType.Cube, "Collar", new Vector3(0f, 0.29f, 0f),
                new Vector3(0.235f, 0.05f, 0.20f * bulk), armored ? armor : shirt);

            Material chestCoverMat = armored ? armor : shirt;
            float chestFrontZ = 0.095f * bulk + 0.0225f;
            float chestSideX = 0.1925f * bulk + 0.0225f;

            // рёбра и позвоночник (спрятаны под слоями плоти)
            GameObject st = Hide(Prim(chest, PrimitiveType.Cube, "Sternum", new Vector3(0f, 0.145f, 0.098f * bulk),
                new Vector3(0.026f, 0.17f, 0.03f), bone));
            GameObject[] ribL = new GameObject[3];
            GameObject[] ribR = new GameObject[3];
            for (int i = 0; i < 3; i++)
            {
                float y = 0.205f - i * 0.055f;
                ribL[i] = Hide(Prim(chest, PrimitiveType.Cube, "RibL" + i, new Vector3(-0.095f * bulk, y, 0.098f * bulk),
                    new Vector3(0.12f * bulk, 0.024f, 0.03f), bone, 0f, 0f, -6f));
                ribR[i] = Hide(Prim(chest, PrimitiveType.Cube, "RibR" + i, new Vector3(0.095f * bulk, y, 0.098f * bulk),
                    new Vector3(0.12f * bulk, 0.024f, 0.03f), bone, 0f, 0f, 6f));
            }
            GameObject sideBoneL = Hide(Prim(chest, PrimitiveType.Cube, "SideBoneL", new Vector3(-0.196f * bulk, 0.145f, 0f),
                new Vector3(0.03f, 0.05f, 0.11f * bulk), bone));
            GameObject sideBoneR = Hide(Prim(chest, PrimitiveType.Cube, "SideBoneR", new Vector3(0.196f * bulk, 0.145f, 0f),
                new Vector3(0.03f, 0.05f, 0.11f * bulk), bone));
            GameObject[] spineBones = new GameObject[3];
            for (int i = 0; i < 3; i++)
                spineBones[i] = Hide(Prim(chest, PrimitiveType.Cube, "SpineBone" + i,
                    new Vector3(0f, 0.2f - i * 0.06f, -0.098f * bulk), new Vector3(0.055f * bulk, 0.042f, 0.03f), bone));

            FleshCover cFrontL = Cover(zChest, Prim(chest, PrimitiveType.Cube, "ChestFrontL",
                new Vector3(-0.0975f * bulk, 0.135f, chestFrontZ),
                new Vector3(0.192f * bulk, 0.285f, 0.045f), chestCoverMat));
            cFrontL.reveals = new[] { ribL[0], ribL[1], ribL[2], ribR[0], ribR[1], ribR[2], st };
            FleshCover cFrontR = Cover(zChest, Prim(chest, PrimitiveType.Cube, "ChestFrontR",
                new Vector3(0.0975f * bulk, 0.135f, chestFrontZ),
                new Vector3(0.192f * bulk, 0.285f, 0.045f), chestCoverMat));
            cFrontR.reveals = new[] { ribL[0], ribL[1], ribL[2], ribR[0], ribR[1], ribR[2], st };
            FleshCover cSideL = Cover(zChest, Prim(chest, PrimitiveType.Cube, "ChestSideL",
                new Vector3(-chestSideX, 0.135f, 0f), new Vector3(0.045f, 0.285f, 0.19f * bulk), chestCoverMat));
            cSideL.reveals = new[] { sideBoneL, sideBoneR };
            FleshCover cSideR = Cover(zChest, Prim(chest, PrimitiveType.Cube, "ChestSideR",
                new Vector3(chestSideX, 0.135f, 0f), new Vector3(0.045f, 0.285f, 0.19f * bulk), chestCoverMat));
            cSideR.reveals = new[] { sideBoneL, sideBoneR };
            FleshCover cBack = Cover(zChest, Prim(chest, PrimitiveType.Cube, "ChestBack",
                new Vector3(0f, 0.135f, -chestFrontZ), new Vector3(0.39f * bulk, 0.285f, 0.045f), chestCoverMat));
            cBack.reveals = spineBones;

            if (armored)
            {
                Attach(cFrontR, Prim(chest, PrimitiveType.Cube, "ChestPlateRidge", new Vector3(0f, 0.135f, chestFrontZ + 0.035f),
                    new Vector3(0.055f, 0.25f, 0.025f), trim));
            }
            if (boss)
            {
                for (int i = 0; i < 5; i++)
                {
                    float x = (i - 2) * 0.075f * bulk;
                    float h = 0.2f * (0.8f + (float)rng.NextDouble() * 0.5f);
                    Attach(cBack, Cone(chest, "BackSpike" + i, new Vector3(x, 0.265f, -0.125f * bulk),
                        0.04f * bulk, h, bone, -30f, 0f, (i - 2) * -7f));
                }
            }

            // ====================== ЖИВОТ ======================
            GoreZone zBelly = Zone(spine, new Vector3(0f, 0.10f, 0f), 0.17f);
            Prim(spine, PrimitiveType.Cube, "BellyCore", new Vector3(0f, 0.10f, 0f),
                new Vector3(0.275f * bulk, 0.195f, 0.17f * bulk), muscle);
            Prim(spine, PrimitiveType.Cube, "BellyCavity", new Vector3(0f, 0.10f, 0.064f * bulk),
                new Vector3(0.17f * bulk, 0.13f, 0.05f), cavity);

            Material bellyCoverMat = (kind == ZombieKind.Bloater || boss || rng.NextDouble() < 0.45f) ? skin : shirt;
            float bellyFrontZ = 0.085f * bulk + 0.0225f;
            float bellySideX = 0.1375f * bulk + 0.0225f;

            GameObject spineBack = Hide(Prim(spine, PrimitiveType.Cube, "BellySpine", new Vector3(0f, 0.10f, -0.09f * bulk),
                new Vector3(0.05f * bulk, 0.15f, 0.035f), bone));
            GameObject gutL = Hide(Prim(spine, PrimitiveType.Sphere, "GutsL", new Vector3(-0.06f * bulk, 0.09f, 0.088f * bulk),
                new Vector3(0.075f, 0.085f, 0.045f), pus));
            GameObject gutR = Hide(Prim(spine, PrimitiveType.Sphere, "GutsR", new Vector3(0.06f * bulk, 0.095f, 0.088f * bulk),
                new Vector3(0.075f, 0.08f, 0.045f), muscle));
            GameObject bellyRibL = Hide(Prim(spine, PrimitiveType.Cube, "BellyRibL", new Vector3(-0.07f * bulk, 0.15f, 0.088f * bulk),
                new Vector3(0.09f * bulk, 0.022f, 0.028f), bone, 0f, 0f, -14f));
            GameObject bellyRibR = Hide(Prim(spine, PrimitiveType.Cube, "BellyRibR", new Vector3(0.07f * bulk, 0.15f, 0.088f * bulk),
                new Vector3(0.09f * bulk, 0.022f, 0.028f), bone, 0f, 0f, 14f));
            GameObject bellyRibL2 = Hide(Prim(spine, PrimitiveType.Cube, "BellyRibL2", new Vector3(-0.07f * bulk, 0.10f, 0.088f * bulk),
                new Vector3(0.08f * bulk, 0.02f, 0.028f), bone, 0f, 0f, -14f));
            GameObject bellyRibR2 = Hide(Prim(spine, PrimitiveType.Cube, "BellyRibR2", new Vector3(0.07f * bulk, 0.10f, 0.088f * bulk),
                new Vector3(0.08f * bulk, 0.02f, 0.028f), bone, 0f, 0f, 14f));

            FleshCover bFrontL = Cover(zBelly, Prim(spine, PrimitiveType.Cube, "BellyFrontL",
                new Vector3(-0.07f * bulk, 0.10f, bellyFrontZ), new Vector3(0.135f * bulk, 0.205f, 0.045f), bellyCoverMat));
            bFrontL.reveals = new[] { gutL, gutR, bellyRibL, bellyRibL2 };
            FleshCover bFrontR = Cover(zBelly, Prim(spine, PrimitiveType.Cube, "BellyFrontR",
                new Vector3(0.07f * bulk, 0.10f, bellyFrontZ), new Vector3(0.135f * bulk, 0.205f, 0.045f), bellyCoverMat));
            bFrontR.reveals = new[] { gutL, gutR, bellyRibR, bellyRibR2 };
            Cover(zBelly, Prim(spine, PrimitiveType.Cube, "BellySideL", new Vector3(-bellySideX, 0.10f, 0f),
                new Vector3(0.045f, 0.205f, 0.17f * bulk), bellyCoverMat));
            Cover(zBelly, Prim(spine, PrimitiveType.Cube, "BellySideR", new Vector3(bellySideX, 0.10f, 0f),
                new Vector3(0.045f, 0.205f, 0.17f * bulk), bellyCoverMat));
            FleshCover bBack = Cover(zBelly, Prim(spine, PrimitiveType.Cube, "BellyBack",
                new Vector3(0f, 0.10f, -bellyFrontZ), new Vector3(0.275f * bulk, 0.205f, 0.045f), bellyCoverMat));
            bBack.reveals = new[] { spineBack };

            // --- руки и ноги (со своими зонами гора) ---
            BuildArm(-1f, bulk, lookTier, armored, boss, skin, skinDark, shirt, blood, muscle, bone, pus, armor, trim, m, rng);
            BuildArm(1f, bulk, lookTier, armored, boss, skin, skinDark, shirt, blood, muscle, bone, pus, armor, trim, m, rng);
            BuildLeg(-1f, bulk, lookTier, armored, boss, pants, skin, skinDark, shoe, muscle, bone, armor, trim, m, rng);
            BuildLeg(1f, bulk, lookTier, armored, boss, pants, skin, skinDark, shoe, muscle, bone, armor, trim, m, rng);

            // --- пустулы и наросты по типам/ранам ---
            int pustules = boss ? 8 : kind == ZombieKind.Bloater ? 8 : kind == ZombieKind.Spitter ? 4 : lookTier >= 2 ? 3 : 0;
            for (int i = 0; i < pustules; i++)
            {
                bool onChest = (i % 2 == 0);
                float side = rng.NextDouble() < 0.5 ? -1f : 1f;
                float sz = (0.032f + (float)rng.NextDouble() * 0.03f) * (kind == ZombieKind.Bloater ? 1.35f : 1f);
                Vector3 pos;
                if (onChest)
                    pos = new Vector3(side * (0.06f + (float)rng.NextDouble() * 0.1f) * bulk, 0.05f + (float)rng.NextDouble() * 0.18f,
                        chestFrontZ + 0.024f);
                else
                    pos = new Vector3(side * (0.03f + (float)rng.NextDouble() * 0.07f) * bulk, 0.02f + (float)rng.NextDouble() * 0.15f,
                        bellyFrontZ + 0.024f);
                var p = Prim(onChest ? chest : spine, PrimitiveType.Sphere, "Pustule" + i, pos,
                    Vector3.one * sz, pus);
                AttachToNearestCover(onChest ? zChest : zBelly, p);
            }

            // --- стартовые повреждения: чем выше раунд/мутация, тем больше уже обнажённых костей ---
            if (kind != ZombieKind.Boss && kind != ZombieKind.Armored)
            {
                if (lookTier >= 1) PrePop(rng, zBelly, 1);
                if (lookTier >= 2)
                {
                    PrePop(rng, zChest, 1);
                    PrePop(rng, armZoneL, 1);
                    PrePop(rng, armZoneR, 1);
                }
                if (lookTier >= 3)
                {
                    PrePop(rng, zChest, 1);
                    PrePop(rng, zBelly, 1);
                    PrePop(rng, thighZoneL, 1);
                    PrePop(rng, thighZoneR, 1);
                    PrePop(rng, shinZoneL, 1);
                    PrePop(rng, zHead, 1);
                }
            }
            if (kind == ZombieKind.Bloater) PrePop(rng, zBelly, 2);
            if (kind == ZombieKind.Spitter) PrePop(rng, zHead, 1);
            if (crawler)
            {
                PrePop(rng, shinZoneL, 2);
                PrePop(rng, shinZoneR, 2);
                PrePop(rng, armZoneL, 1);
                PrePop(rng, armZoneR, 1);
            }
            if (boss)
            {
                PrePop(rng, zChest, 2);
                PrePop(rng, zBelly, 2);
                PrePop(rng, armZoneL, 1);
                PrePop(rng, armZoneR, 1);
                PrePop(rng, thighZoneL, 1);
                PrePop(rng, thighZoneR, 1);
            }

            // стартовая поза
            ApplyPose(0f);
        }

        private void BuildArm(float side, float b, int lookTier, bool armored, bool boss,
            Material skin, Material skinDark, Material shirt, Material blood, Material muscle, Material bone,
            Material pus, Material armor, Material trim, MaterialLibrary m, System.Random rng)
        {
            Transform shoulder = side < 0f ? shoulderL : shoulderR;
            Transform elbow = side < 0f ? elbowL : elbowR;
            Material coverMat = armored ? armor : skin;

            // ----- плечо -----
            GoreZone zUpper = Zone(shoulder, new Vector3(0f, -0.19f, 0f), 0.13f);
            if (side < 0f) armZoneL = zUpper; else armZoneR = zUpper;

            Prim(shoulder, PrimitiveType.Cube, "UpperArmCore", new Vector3(0f, -0.19f, 0f),
                new Vector3(0.09f * b, 0.24f, 0.095f * b), muscle);
            float uaZ = 0.0475f * b;
            float uaX = 0.045f * b;
            GameObject uBoneF = Hide(Prim(shoulder, PrimitiveType.Cube, "UpperArmBoneF", new Vector3(0f, -0.2f, uaZ + 0.004f),
                new Vector3(0.034f, 0.2f, 0.03f), bone));
            GameObject uBoneS = Hide(Prim(shoulder, PrimitiveType.Cube, "UpperArmBoneS", new Vector3(side * (uaX + 0.003f), -0.2f, 0f),
                new Vector3(0.03f, 0.19f, 0.034f), bone));
            GameObject uBoneB = Hide(Prim(shoulder, PrimitiveType.Cube, "UpperArmBoneB", new Vector3(0f, -0.2f, -(uaZ + 0.004f)),
                new Vector3(0.034f, 0.2f, 0.03f), bone));
            GameObject[] upperBones = { uBoneF, uBoneS, uBoneB };

            FleshCover cSleeve = Cover(zUpper, Prim(shoulder, PrimitiveType.Cube, "Sleeve",
                new Vector3(0f, -0.085f, 0f), new Vector3(0.138f * b, 0.14f, 0.142f * b), armored ? armor : shirt));
            cSleeve.reveals = upperBones;
            if (boss)
            {
                Attach(cSleeve,
                    Cone(shoulder, "ShoulderSpikeA", new Vector3(side * 0.05f * b, 0.055f, 0f), 0.04f * b, 0.24f, bone, 0f, 0f, -side * 42f),
                    Cone(shoulder, "ShoulderSpikeB", new Vector3(side * 0.02f * b, 0.05f, -0.06f), 0.034f, 0.18f, bone, -25f, 0f, -side * 20f));
            }
            if (armored)
            {
                FleshCover cPauldron = Cover(zUpper, Prim(shoulder, PrimitiveType.Cube, "Pauldron",
                    new Vector3(side * 0.012f * b, 0.01f, 0f), new Vector3(0.18f * b, 0.085f, 0.185f * b), armor));
                cPauldron.reveals = upperBones;
                Attach(cPauldron, Prim(shoulder, PrimitiveType.Cube, "PauldronTrim",
                    new Vector3(side * 0.1f * b, 0.015f, 0f), new Vector3(0.035f, 0.06f, 0.16f * b), trim));
            }

            FleshCover cUaF = Cover(zUpper, Prim(shoulder, PrimitiveType.Cube, "UpperArmFront",
                new Vector3(0f, -0.2f, uaZ + 0.0225f), new Vector3(0.105f * b, 0.22f, 0.045f), coverMat));
            cUaF.reveals = upperBones;
            FleshCover cUaS = Cover(zUpper, Prim(shoulder, PrimitiveType.Cube, "UpperArmOuter",
                new Vector3(side * (uaX + 0.0225f), -0.2f, 0f), new Vector3(0.045f, 0.22f, 0.10f * b), coverMat));
            cUaS.reveals = upperBones;
            FleshCover cUaB = Cover(zUpper, Prim(shoulder, PrimitiveType.Cube, "UpperArmBack",
                new Vector3(0f, -0.2f, -(uaZ + 0.0225f)), new Vector3(0.105f * b, 0.22f, 0.045f), coverMat));
            cUaB.reveals = upperBones;
            if (!armored && rng.NextDouble() < 0.6)
            {
                Attach(cUaF, Prim(shoulder, PrimitiveType.Cube, "ArmBlood",
                    new Vector3(side * 0.015f, -0.21f, uaZ + 0.05f), new Vector3(0.045f, 0.07f, 0.012f), blood,
                    0f, 0f, side * 14f));
            }

            // ----- предплечье -----
            GoreZone zFore = Zone(elbow, new Vector3(0f, -0.19f, 0f), 0.12f);
            Prim(elbow, PrimitiveType.Cube, "ForearmCore", new Vector3(0f, -0.19f, 0f),
                new Vector3(0.082f * b, 0.30f, 0.086f * b), muscle);
            float faZ = 0.043f * b;
            float faX = 0.041f * b;
            GameObject fBoneF = Hide(Prim(elbow, PrimitiveType.Cube, "ForearmBoneF", new Vector3(0.008f, -0.19f, faZ + 0.004f),
                new Vector3(0.032f, 0.25f, 0.028f), bone));
            GameObject fBoneS = Hide(Prim(elbow, PrimitiveType.Cube, "ForearmBoneS", new Vector3(side * (faX + 0.003f), -0.19f, 0f),
                new Vector3(0.028f, 0.24f, 0.032f), bone));
            GameObject fBoneB = Hide(Prim(elbow, PrimitiveType.Cube, "ForearmBoneB", new Vector3(0f, -0.19f, -(faZ + 0.004f)),
                new Vector3(0.032f, 0.25f, 0.028f), bone));
            GameObject[] foreBones = { fBoneF, fBoneS, fBoneB };

            FleshCover cFaF = Cover(zFore, Prim(elbow, PrimitiveType.Cube, "ForearmFront",
                new Vector3(0f, -0.185f, faZ + 0.0225f), new Vector3(0.095f * b, 0.285f, 0.045f), coverMat));
            cFaF.reveals = foreBones;
            FleshCover cFaS = Cover(zFore, Prim(elbow, PrimitiveType.Cube, "ForearmOuter",
                new Vector3(side * (faX + 0.0225f), -0.185f, 0f), new Vector3(0.045f, 0.285f, 0.09f * b), coverMat));
            cFaS.reveals = foreBones;
            FleshCover cFaB = Cover(zFore, Prim(elbow, PrimitiveType.Cube, "ForearmBack",
                new Vector3(0f, -0.185f, -(faZ + 0.0225f)), new Vector3(0.095f * b, 0.285f, 0.045f), coverMat));
            cFaB.reveals = foreBones;
            if (rng.NextDouble() < 0.5)
            {
                Attach(cFaF, Prim(elbow, PrimitiveType.Cube, "ForearmBlood",
                    new Vector3(side * 0.012f, -0.2f, faZ + 0.05f), new Vector3(0.045f, 0.055f, 0.012f), blood));
            }

            // локтевой сустав, кисть и пальцы остаются всегда
            Prim(elbow, PrimitiveType.Sphere, "ElbowJoint", Vector3.zero,
                new Vector3(0.118f * b, 0.118f, 0.118f * b), skinDark);
            Prim(elbow, PrimitiveType.Cube, "Palm", new Vector3(0f, -0.33f, 0.005f),
                new Vector3(0.088f * b, 0.11f, 0.048f), skinDark);
            Prim(elbow, PrimitiveType.Cube, "Fingers", new Vector3(0f, -0.415f, 0.028f),
                new Vector3(0.082f * b, 0.085f, 0.036f), skin, 24f, 0f, 0f);
            Prim(elbow, PrimitiveType.Cube, "Thumb", new Vector3(-side * 0.052f * b, -0.355f, 0.032f),
                new Vector3(0.028f, 0.062f, 0.03f), skin, 15f, 0f, side * 28f);
            if (boss)
            {
                for (int i = -1; i <= 1; i++)
                    Prim(elbow, PrimitiveType.Cube, "Claw" + (i + 1),
                        new Vector3(i * 0.03f * b, -0.472f, 0.068f), new Vector3(0.02f, 0.075f, 0.02f),
                        bone, 34f, 0f, 0f);
            }
        }

        private void BuildLeg(float side, float b, int lookTier, bool armored, bool boss,
            Material pants, Material skin, Material skinDark, Material shoe, Material muscle, Material bone,
            Material armor, Material trim, MaterialLibrary m, System.Random rng)
        {
            Transform hip = side < 0f ? hipL : hipR;
            Transform knee = side < 0f ? kneeL : kneeR;
            bool torn = rng.NextDouble() < (0.3f + lookTier * 0.12f);
            bool bareShin = rng.NextDouble() < (0.3f + lookTier * 0.12f);

            // ----- бедро -----
            GoreZone zThigh = Zone(hip, new Vector3(0f, -0.21f, 0f), 0.15f);
            if (side < 0f) thighZoneL = zThigh; else thighZoneR = zThigh;

            Prim(hip, PrimitiveType.Sphere, "HipJoint", new Vector3(0f, -0.02f, 0f),
                new Vector3(0.19f * b, 0.2f, 0.2f * b), pants);
            Prim(hip, PrimitiveType.Cube, "ThighCore", new Vector3(0f, -0.21f, 0f),
                new Vector3(0.13f * b, 0.40f, 0.14f * b), muscle);
            float thZ = 0.07f * b;
            float thX = 0.065f * b;
            GameObject tBoneF = Hide(Prim(hip, PrimitiveType.Cube, "FemurBoneF", new Vector3(0f, -0.21f, thZ + 0.004f),
                new Vector3(0.042f, 0.34f, 0.036f), bone));
            GameObject tBoneS = Hide(Prim(hip, PrimitiveType.Cube, "FemurBoneS", new Vector3(side * (thX + 0.003f), -0.21f, 0f),
                new Vector3(0.036f, 0.33f, 0.042f), bone));
            GameObject tBoneB = Hide(Prim(hip, PrimitiveType.Cube, "FemurBoneB", new Vector3(0f, -0.21f, -(thZ + 0.004f)),
                new Vector3(0.042f, 0.34f, 0.036f), bone));
            GameObject[] thighBones = { tBoneF, tBoneS, tBoneB };

            Material frontMat = armored ? armor : (torn ? skin : pants);
            Material outerMat = armored ? armor : pants;
            FleshCover cThF = Cover(zThigh, Prim(hip, PrimitiveType.Cube, "ThighFront",
                new Vector3(0f, -0.21f, thZ + 0.0225f), new Vector3(0.15f * b, 0.43f, 0.045f), frontMat));
            cThF.reveals = thighBones;
            FleshCover cThS = Cover(zThigh, Prim(hip, PrimitiveType.Cube, "ThighOuter",
                new Vector3(side * (thX + 0.0225f), -0.21f, 0f), new Vector3(0.045f, 0.43f, 0.14f * b), outerMat));
            cThS.reveals = thighBones;
            FleshCover cThB = Cover(zThigh, Prim(hip, PrimitiveType.Cube, "ThighBack",
                new Vector3(0f, -0.21f, -(thZ + 0.0225f)), new Vector3(0.15f * b, 0.43f, 0.045f), pants));
            cThB.reveals = thighBones;
            Attach(cThS, Prim(hip, PrimitiveType.Cube, "Pocket",
                new Vector3(side * (thX + 0.046f), -0.1f, 0f), new Vector3(0.012f, 0.1f, 0.095f), m.ZombieBelt));

            // ----- голень -----
            GoreZone zShin = Zone(knee, new Vector3(0f, -0.19f, 0.01f), 0.14f);
            if (side < 0f) shinZoneL = zShin; else shinZoneR = zShin;

            Prim(knee, PrimitiveType.Sphere, "KneeJoint", new Vector3(0f, 0f, 0.005f),
                new Vector3(0.142f * b, 0.145f, 0.15f * b), bareShin ? skinDark : pants);
            Prim(knee, PrimitiveType.Cube, "ShinCore", new Vector3(0f, -0.19f, 0f),
                new Vector3(0.11f * b, 0.36f, 0.12f * b), muscle);
            float shZ = 0.06f * b;
            float shX = 0.055f * b;
            GameObject sBoneF = Hide(Prim(knee, PrimitiveType.Cube, "TibiaBoneF", new Vector3(0f, -0.19f, shZ + 0.004f),
                new Vector3(0.036f, 0.32f, 0.03f), bone));
            GameObject sBoneS = Hide(Prim(knee, PrimitiveType.Cube, "TibiaBoneS", new Vector3(side * (shX + 0.003f), -0.19f, 0f),
                new Vector3(0.03f, 0.30f, 0.036f), bone));
            GameObject sBoneB = Hide(Prim(knee, PrimitiveType.Cube, "TibiaBoneB", new Vector3(0f, -0.19f, -(shZ + 0.004f)),
                new Vector3(0.036f, 0.32f, 0.03f), bone));
            GameObject[] shinBones = { sBoneF, sBoneS, sBoneB };

            Material shinMat = armored ? armor : (bareShin ? skin : pants);
            FleshCover cShF = Cover(zShin, Prim(knee, PrimitiveType.Cube, "ShinFront",
                new Vector3(0f, -0.185f, shZ + 0.0225f), new Vector3(0.128f * b, 0.40f, 0.045f), shinMat));
            cShF.reveals = shinBones;
            FleshCover cShS = Cover(zShin, Prim(knee, PrimitiveType.Cube, "ShinOuter",
                new Vector3(side * (shX + 0.0225f), -0.185f, 0f), new Vector3(0.045f, 0.40f, 0.12f * b), shinMat));
            cShS.reveals = shinBones;
            FleshCover cShB = Cover(zShin, Prim(knee, PrimitiveType.Cube, "ShinBack",
                new Vector3(0f, -0.185f, -(shZ + 0.0225f)), new Vector3(0.128f * b, 0.40f, 0.045f), shinMat));
            cShB.reveals = shinBones;

            if (armored)
            {
                FleshCover cKneePad = Cover(zShin, Prim(knee, PrimitiveType.Cube, "KneePad",
                    new Vector3(0f, 0.005f, 0.095f), new Vector3(0.17f * b, 0.135f, 0.06f), armor));
                cKneePad.reveals = shinBones;
                Attach(cKneePad, Prim(knee, PrimitiveType.Cube, "KneePadTrim",
                    new Vector3(0f, 0.005f, 0.13f), new Vector3(0.13f * b, 0.03f, 0.02f), trim));
            }

            Prim(knee, PrimitiveType.Cube, "Foot", new Vector3(0f, -0.415f, 0.062f),
                new Vector3(0.12f * b, 0.085f, 0.25f), shoe);
            Prim(knee, PrimitiveType.Cube, "Sole", new Vector3(0f, -0.452f, 0.062f),
                new Vector3(0.13f * b, 0.022f, 0.258f), skinDark);
            if (boss)
                Cone(knee, "ShinSpike", new Vector3(0f, -0.12f, -0.09f * b), 0.045f, 0.2f, bone, -68f, 0f, 0f);
        }

        // ------------------------------------------------------------------
        //  Вспомогательные методы сборки / гора
        // ------------------------------------------------------------------

        private GoreZone Zone(Transform node, Vector3 localCenter, float fraction)
        {
            var z = new GoreZone { node = node, localCenter = localCenter, fraction = fraction };
            zones.Add(z);
            return z;
        }

        private static FleshCover Cover(GoreZone zone, GameObject go)
        {
            var c = new FleshCover { go = go };
            zone.covers.Add(c);
            return c;
        }

        private static void Attach(FleshCover cover, params GameObject[] extras)
        {
            if (cover == null) return;
            if (cover.extras == null) cover.extras = new List<GameObject>();
            cover.extras.AddRange(extras);
        }

        private static void AttachToNearestCover(GoreZone zone, GameObject extra)
        {
            FleshCover best = null;
            float bestD = float.MaxValue;
            for (int i = 0; i < zone.covers.Count; i++)
            {
                FleshCover c = zone.covers[i];
                if (c.removed || c.go == null) continue;
                float d = (c.go.transform.position - extra.transform.position).sqrMagnitude;
                if (d < bestD) { bestD = d; best = c; }
            }
            if (best != null) Attach(best, extra);
        }

        private static GameObject Hide(GameObject go)
        {
            go.SetActive(false);
            return go;
        }

        private void PrePop(System.Random rng, GoreZone zone, int count)
        {
            if (zone == null) return;
            for (int n = 0; n < count; n++)
            {
                var remaining = new List<FleshCover>();
                for (int i = 0; i < zone.covers.Count; i++)
                {
                    FleshCover c = zone.covers[i];
                    if (!c.removed && c.go != null) remaining.Add(c);
                }
                if (remaining.Count == 0) break;
                FleshCover pick = remaining[rng.Next(0, remaining.Count)];
                pick.removed = true;
                if (pick.extras != null)
                    for (int i = 0; i < pick.extras.Count; i++) if (pick.extras[i] != null) pick.extras[i].SetActive(false);
                if (pick.reveals != null)
                    for (int i = 0; i < pick.reveals.Length; i++) if (pick.reveals[i] != null) pick.reveals[i].SetActive(true);
                pick.go.SetActive(false);
            }
        }

        private void ConfigureGait(System.Random rng)
        {
            timeSeed = (float)rng.NextDouble() * 20f;
            walkPhase = (float)rng.NextDouble() * 6.28f;
            limpL = 1f; limpR = 1f;

            hunch = 11f + (float)rng.NextDouble() * 10f;
            baseRaiseL = 56f + (float)rng.NextDouble() * 22f;
            baseRaiseR = 56f + (float)rng.NextDouble() * 22f;
            baseElbowL = 14f + (float)rng.NextDouble() * 20f;
            baseElbowR = 14f + (float)rng.NextDouble() * 20f;
            outL = 7f + (float)rng.NextDouble() * 8f;
            outR = 7f + (float)rng.NextDouble() * 8f;
            strideScale = 1f;
            swayScale = 1f;
            cadence = 1f;
            wobble = 0f;
            heavy = false;

            switch (kind)
            {
                case ZombieKind.Runner:
                    hunch = 23f + (float)rng.NextDouble() * 7f;
                    baseRaiseL = 10f + (float)rng.NextDouble() * 12f;
                    baseRaiseR = 10f + (float)rng.NextDouble() * 12f;
                    baseElbowL = 44f + (float)rng.NextDouble() * 16f;
                    baseElbowR = 44f + (float)rng.NextDouble() * 16f;
                    outL = 8f + (float)rng.NextDouble() * 5f;
                    outR = 8f + (float)rng.NextDouble() * 5f;
                    strideScale = 1.28f;
                    swayScale = 0.72f;
                    cadence = 1.18f;
                    break;
                case ZombieKind.Bloater:
                    hunch = 5f + (float)rng.NextDouble() * 5f;
                    baseRaiseL = 42f + (float)rng.NextDouble() * 12f;
                    baseRaiseR = 42f + (float)rng.NextDouble() * 12f;
                    baseElbowL = 12f + (float)rng.NextDouble() * 12f;
                    baseElbowR = 12f + (float)rng.NextDouble() * 12f;
                    outL = 26f + (float)rng.NextDouble() * 12f;
                    outR = 26f + (float)rng.NextDouble() * 12f;
                    strideScale = 0.74f;
                    swayScale = 1.85f;
                    cadence = 0.8f;
                    heavy = true;
                    break;
                case ZombieKind.Spitter:
                    hunch = 14f + (float)rng.NextDouble() * 6f;
                    baseRaiseL = 38f + (float)rng.NextDouble() * 16f;
                    baseRaiseR = 18f + (float)rng.NextDouble() * 10f;
                    baseElbowL = 18f + (float)rng.NextDouble() * 12f;
                    baseElbowR = 78f + (float)rng.NextDouble() * 12f;
                    outL = 9f + (float)rng.NextDouble() * 6f;
                    outR = 12f + (float)rng.NextDouble() * 8f;
                    strideScale = 0.92f;
                    swayScale = 1.1f;
                    break;
                case ZombieKind.Armored:
                    hunch = 7f + (float)rng.NextDouble() * 5f;
                    baseRaiseL = 34f + (float)rng.NextDouble() * 16f;
                    baseRaiseR = 34f + (float)rng.NextDouble() * 16f;
                    baseElbowL = 20f + (float)rng.NextDouble() * 12f;
                    baseElbowR = 20f + (float)rng.NextDouble() * 12f;
                    outL = 11f + (float)rng.NextDouble() * 6f;
                    outR = 11f + (float)rng.NextDouble() * 6f;
                    strideScale = 0.88f;
                    swayScale = 0.8f;
                    heavy = true;
                    break;
                case ZombieKind.Boss:
                    hunch = 14f + (float)rng.NextDouble() * 7f;
                    baseRaiseL = 28f + (float)rng.NextDouble() * 14f;
                    baseRaiseR = 28f + (float)rng.NextDouble() * 14f;
                    baseElbowL = 24f + (float)rng.NextDouble() * 16f;
                    baseElbowR = 24f + (float)rng.NextDouble() * 16f;
                    outL = 22f + (float)rng.NextDouble() * 10f;
                    outR = 22f + (float)rng.NextDouble() * 10f;
                    strideScale = 0.82f;
                    swayScale = 1.55f;
                    cadence = 0.7f;
                    heavy = true;
                    break;
                case ZombieKind.Crawler:
                    hunch = 12f;
                    baseRaiseL = 78f;
                    baseRaiseR = 78f;
                    baseElbowL = 24f;
                    baseElbowR = 24f;
                    outL = 14f;
                    outR = 14f;
                    strideScale = 1f;
                    swayScale = 1f;
                    cadence = 1.3f;
                    break;
                default:
                    if (rng.NextDouble() < 0.38)
                    {
                        if (rng.NextDouble() < 0.5) limpL = 0.5f; else limpR = 0.5f;
                    }
                    if (rng.NextDouble() < 0.35)
                    {
                        if (rng.NextDouble() < 0.5) baseRaiseL = 24f + (float)rng.NextDouble() * 20f;
                        else baseRaiseR = 24f + (float)rng.NextDouble() * 20f;
                    }
                    break;
            }
            wobble = limpR < 1f ? 2.4f : (limpL < 1f ? -2.4f : 0f);
        }

        // ------------------------------------------------------------------
        //  Кровь и гор при попадании
        // ------------------------------------------------------------------

        /// <summary>
        /// Вызывается при каждом попадании по зомби (до смерти): брызги крови, кровавое пятно на теле,
        /// отдача от удара и отрыв куска плоти с обнажением костей в месте попадания.
        /// </summary>
        public void OnHit(Vector3 point, Vector3 direction, float damage, bool headshot)
        {
            if (ragdoll) return;

            Vector3 outward = direction.sqrMagnitude > 0.0001f ? -direction.normalized : transform.root.forward;
            float sizeMult = Mathf.Lerp(1f, 1.35f, Mathf.InverseLerp(1f, 2.8f, scaleFactor));
            Effects.BloodSpray(point, outward, (headshot ? 1.25f : 1f) * sizeMult, headshot ? 9 : 6, headshot);
            AddBloodSplat(point, outward, headshot);

            // Короткая отдача корпуса в сторону от удара.
            Vector3 localOut = transform.root.InverseTransformDirection(outward);
            flinch = Mathf.Min(1f, flinch + (headshot ? 0.95f : 0.65f));
            flinchPitch = localOut.z * 9f;
            flinchRoll = -localOut.x * 7f;

            if (damage <= 0f) return;

            EnsureThresholds();
            GoreZone zone = NearestZone(point, true);
            if (zone == null) return;

            zone.accum += damage * (headshot ? 1.35f : 1f);
            int guard = 0;
            while (zone.HasCovers && zone.accum >= zone.threshold && guard++ < 4)
            {
                zone.accum -= zone.threshold;
                PopCover(zone, point, outward, Mathf.Clamp(0.85f + damage / 50f, 0.8f, 1.7f));
            }
        }

        private void EnsureThresholds()
        {
            if (thresholdsReady) return;
            thresholdsReady = true;
            float hp = Mathf.Max(30f, maxHp);
            for (int i = 0; i < zones.Count; i++)
                zones[i].threshold = Mathf.Clamp(hp * zones[i].fraction, 10f, 58f);
        }

        private GoreZone NearestZone(Vector3 point, bool onlyWithCovers)
        {
            GoreZone best = null;
            float bestD = float.MaxValue;
            for (int i = 0; i < zones.Count; i++)
            {
                GoreZone z = zones[i];
                if (z.node == null) continue;
                if (onlyWithCovers && !z.HasCovers) continue;
                Vector3 c = z.node.TransformPoint(z.localCenter);
                float d = (c - point).sqrMagnitude;
                if (d < bestD) { bestD = d; best = z; }
            }
            return best;
        }

        private void PopCover(GoreZone zone, Vector3 hitPoint, Vector3 outward, float power)
        {
            FleshCover pick = null;
            float bestD = float.MaxValue;
            for (int i = 0; i < zone.covers.Count; i++)
            {
                FleshCover c = zone.covers[i];
                if (c.removed || c.go == null) continue;
                float d = (c.go.transform.position - hitPoint).sqrMagnitude * (0.85f + Random.value * 0.3f);
                if (d < bestD) { bestD = d; pick = c; }
            }
            if (pick == null) return;

            pick.removed = true;
            GameObject go = pick.go;
            Vector3 worldPos = go.transform.position;
            Quaternion worldRot = go.transform.rotation;
            Vector3 worldScale = go.transform.lossyScale;
            Renderer rend = go.GetComponent<Renderer>();
            Material mat = rend != null ? rend.sharedMaterial : null;

            if (pick.extras != null)
            {
                for (int i = 0; i < pick.extras.Count; i++)
                    if (pick.extras[i] != null) pick.extras[i].SetActive(false);
            }
            if (pick.reveals != null)
            {
                for (int i = 0; i < pick.reveals.Length; i++)
                    if (pick.reveals[i] != null) pick.reveals[i].SetActive(true);
            }
            go.SetActive(false);

            // Кусок плоти/одежды улетает от тела, увлекая брызги крови.
            Vector3 push = outward.sqrMagnitude > 0.001f ? outward : transform.root.forward;
            GoreChunk.Spawn(worldPos, worldRot, worldScale * 0.84f, mat, push, power);
            Effects.BloodSpray(worldPos, push, 1.45f, 10, true);
        }

        private void AddBloodSplat(Vector3 point, Vector3 outward, bool headshot)
        {
            if (splatCount >= 14) return;
            GoreZone zone = NearestZone(point, false);
            if (zone == null || zone.node == null) return;
            splatCount++;

            Vector3 normal = outward.sqrMagnitude > 0.001f ? outward : transform.root.forward;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "BloodSplat";
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.position = point + normal * 0.024f;
            Vector3 up = Mathf.Abs(Vector3.Dot(normal, Vector3.up)) > 0.92f ? Vector3.forward : Vector3.up;
            go.transform.rotation = Quaternion.LookRotation(normal, up) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            float k = headshot ? 0.82f : 1f;
            go.transform.localScale = new Vector3(Random.Range(0.05f, 0.105f) * k, Random.Range(0.04f, 0.09f) * k, 0.012f);
            go.transform.SetParent(zone.node, true);

            Renderer r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = Random.value < 0.55f ? Game.Materials.Blood : Game.Materials.ZombieWound;
        }

        // ------------------------------------------------------------------
        //  Анимация
        // ------------------------------------------------------------------

        public void PlayAttack()
        {
            attack = 1f;
        }

        public void Animate(float dt, float speed, float time)
        {
            if (ragdoll) return;
            if (dt > 0.05f) dt = 0.05f;

            float targetGait = Mathf.Clamp01(speed / (crawler ? 0.85f : 1.7f));
            gait = Mathf.MoveTowards(gait, targetGait, dt * 3.6f);
            walkPhase += dt * (0.9f + speed * 4.3f) * cadence;
            attack = Mathf.MoveTowards(attack, 0f, dt * (kind == ZombieKind.Boss ? 1.9f : 2.9f));
            flinch = Mathf.MoveTowards(flinch, 0f, dt * 4.2f);

            twitchTimer -= dt;
            if (twitchTimer <= 0f)
            {
                twitchTimer = Random.Range(1.2f, 4.0f);
                twitch = 1f;
            }
            twitch = Mathf.MoveTowards(twitch, 0f, dt * 3.2f);

            if (eyeLight != null && eyeLight.enabled)
                eyeLight.intensity = eyeBaseIntensity * (0.84f + 0.16f * Mathf.Sin(time * 6.2f + timeSeed));

            ApplyPose(time);
        }

        private void ApplyPose(float time)
        {
            if (crawler)
            {
                ApplyCrawlerPose(time);
                return;
            }

            float s = Mathf.Sin(walkPhase);
            float c = Mathf.Cos(walkPhase);
            float g = gait;
            float breathe = Mathf.Sin(time * 1.4f + timeSeed * 3f);
            float jerk = twitch * Mathf.Sin(time * 44f + timeSeed * 7f);
            float a = attack;
            float fp = flinchPitch * flinch;
            float fr = flinchRoll * flinch;

            float stride = 26f * strideScale * g;
            float thighL = -s * stride * limpL;
            float thighR = s * stride * limpR;
            float kneeAL = 7f + Mathf.Max(0f, c) * 40f * g * limpL;
            float kneeAR = 7f + Mathf.Max(0f, -c) * 40f * g * limpR;

            float roll = s * g * 3.6f * swayScale + Mathf.Sin(time * 1.25f + timeSeed) * 1.6f * swayScale + wobble;
            float bob = -0.024f * g * Mathf.Abs(s) * (heavy ? 1.35f : 1f);
            float lunge = a * 0.09f * (kind == ZombieKind.Boss ? 1.55f : 1f);
            transform.localPosition = new Vector3(s * g * 0.02f * swayScale, bob, lunge);
            transform.localRotation = Quaternion.Euler(0f, 0f, roll * 0.55f);

            float attackLean = kind == ZombieKind.Boss ? 8f : 4f;
            hips.localRotation = Quaternion.Euler(1.5f + a * attackLean + fp * 0.3f, -s * 5f * g, roll * 0.5f + fr * 0.3f);
            spine.localRotation = Quaternion.Euler(hunch * 0.55f + breathe * 0.8f + jerk * 1.4f + a * 5f + fp * 0.45f,
                s * 4f * g, -roll * 0.3f + fr * 0.45f);
            chest.localRotation = Quaternion.Euler(hunch * 0.55f + breathe * 1.1f + jerk * 1.2f + a * 6f + fp * 0.5f,
                s * 7f * g + jerk * 2f, -roll * 0.25f + fr * 0.45f);
            neck.localRotation = Quaternion.Euler(hunch * 0.8f + a * 6f + fp * 0.3f, jerk * 8f,
                jerk * 4f + Mathf.Sin(time * 0.9f + timeSeed) * 3f);
            head.localRotation = Quaternion.Euler(-hunch * 0.85f - a * 6f + fp * 0.25f + Mathf.Sin(time * 1.7f + timeSeed) * 3f,
                Mathf.Sin(time * 0.7f + timeSeed) * 6f + jerk * 6f,
                Mathf.Sin(time * 1.1f + timeSeed) * 5f + jerk * 5f);

            hipL.localRotation = Quaternion.Euler(thighL, 0f, 0f);
            hipR.localRotation = Quaternion.Euler(thighR, 0f, 0f);
            kneeL.localRotation = Quaternion.Euler(kneeAL, 0f, 0f);
            kneeR.localRotation = Quaternion.Euler(kneeAR, 0f, 0f);

            float armWaveL = Mathf.Sin(walkPhase + 0.7f) * (4.5f * g + 1.6f) + breathe * 1.5f;
            float armWaveR = Mathf.Sin(walkPhase - 0.4f) * (4.5f * g + 1.6f) - breathe * 1.3f;
            float reachL, reachR, elbowAL, elbowAR;

            switch (kind)
            {
                case ZombieKind.Runner:
                    reachL = baseRaiseL + Mathf.Sin(walkPhase) * 40f * g + a * 55f + jerk * 4f;
                    reachR = baseRaiseR - Mathf.Sin(walkPhase) * 40f * g + a * 55f - jerk * 4f;
                    elbowAL = baseElbowL + Mathf.Max(0f, -Mathf.Sin(walkPhase)) * 28f * g + a * 20f;
                    elbowAR = baseElbowR + Mathf.Max(0f, Mathf.Sin(walkPhase)) * 28f * g + a * 20f;
                    break;
                case ZombieKind.Spitter:
                    reachL = baseRaiseL + armWaveL + a * 22f + jerk * 5f;
                    reachR = baseRaiseR + Mathf.Sin(time * 2.1f + timeSeed) * 5f + a * 38f + Mathf.Sin(time * 5f) * 2f;
                    elbowAL = baseElbowL + 5f * g * Mathf.Sin(walkPhase + 1.2f) + a * 20f;
                    elbowAR = baseElbowR + a * 16f;
                    break;
                case ZombieKind.Bloater:
                    reachL = baseRaiseL + armWaveL * 0.6f + a * 20f + jerk * 4f;
                    reachR = baseRaiseR + armWaveR * 0.6f + a * 20f - jerk * 4f;
                    elbowAL = baseElbowL + 4f * g * Mathf.Sin(walkPhase + 1.2f) + a * 18f;
                    elbowAR = baseElbowR - 4f * g * Mathf.Sin(walkPhase - 0.5f) + a * 18f;
                    break;
                case ZombieKind.Boss:
                    reachL = baseRaiseL + armWaveL * 1.4f + a * 74f + jerk * 6f;
                    reachR = baseRaiseR + armWaveR * 1.4f + a * 74f - jerk * 6f;
                    elbowAL = baseElbowL + a * 34f;
                    elbowAR = baseElbowR + a * 34f;
                    break;
                case ZombieKind.Armored:
                    reachL = baseRaiseL + armWaveL * 0.8f + a * 26f + jerk * 3f;
                    reachR = baseRaiseR + armWaveR * 0.8f + a * 26f - jerk * 3f;
                    elbowAL = baseElbowL + 4f * g * Mathf.Sin(walkPhase + 1.2f) + a * 20f;
                    elbowAR = baseElbowR - 4f * g * Mathf.Sin(walkPhase - 0.5f) + a * 20f;
                    break;
                default:
                    reachL = baseRaiseL + armWaveL + a * 24f + jerk * 5f;
                    reachR = baseRaiseR + armWaveR + a * 24f - jerk * 5f;
                    elbowAL = baseElbowL + 5f * g * Mathf.Sin(walkPhase + 1.2f) + a * 22f;
                    elbowAR = baseElbowR + 5f * g * Mathf.Sin(walkPhase + 0.5f) + a * 22f;
                    break;
            }

            shoulderL.localRotation = Quaternion.Euler(-reachL, 0f, -outL);
            shoulderR.localRotation = Quaternion.Euler(-reachR, 0f, outR);
            elbowL.localRotation = Quaternion.Euler(-elbowAL, 0f, 0f);
            elbowR.localRotation = Quaternion.Euler(-elbowAR, 0f, 0f);
        }

        private void ApplyCrawlerPose(float time)
        {
            float s = Mathf.Sin(walkPhase);
            float g = gait;
            float breathe = Mathf.Sin(time * 1.5f + timeSeed * 3f);
            float jerk = twitch * Mathf.Sin(time * 44f + timeSeed * 7f);
            float a = attack;
            float fp = flinchPitch * flinch;

            // Корпус низко над землёй, руки гребут по земле, ноги волочатся сзади.
            transform.localPosition = new Vector3(s * 0.025f * g, -0.60f + Mathf.Abs(s) * 0.02f * g, a * 0.11f);
            transform.localRotation = Quaternion.Euler(0f, 0f, s * 4f * g);

            hips.localRotation = Quaternion.Euler(56f + s * 3f * g + a * 6f, -s * 5f * g, s * 4f * g);
            spine.localRotation = Quaternion.Euler(-18f + breathe * 0.8f + jerk * 1.2f + a * 4f + fp * 0.4f, s * 4f * g, -s * 2f * g);
            chest.localRotation = Quaternion.Euler(-16f + breathe * 1.0f + jerk * 1.2f + a * 5f + fp * 0.5f, s * 6f * g, -s * 2f * g);
            neck.localRotation = Quaternion.Euler(-26f + jerk * 4f, jerk * 7f, 0f);
            head.localRotation = Quaternion.Euler(-30f + Mathf.Sin(time * 1.4f + timeSeed) * 4f,
                Mathf.Sin(time * 0.8f + timeSeed) * 8f, jerk * 5f);

            hipL.localRotation = Quaternion.Euler(6f + s * 10f * g, 0f, 4f);
            hipR.localRotation = Quaternion.Euler(6f - s * 10f * g, 0f, -4f);
            kneeL.localRotation = Quaternion.Euler(28f + Mathf.Max(0f, s) * 18f * g, 0f, 0f);
            kneeR.localRotation = Quaternion.Euler(28f + Mathf.Max(0f, -s) * 18f * g, 0f, 0f);

            shoulderL.localRotation = Quaternion.Euler(-(78f + s * 24f * g + a * 35f), 0f, -outL);
            shoulderR.localRotation = Quaternion.Euler(-(78f - s * 24f * g + a * 35f), 0f, outR);
            elbowL.localRotation = Quaternion.Euler(-(baseElbowL + Mathf.Max(0f, -s) * 20f * g + a * 20f), 0f, 0f);
            elbowR.localRotation = Quaternion.Euler(-(baseElbowR + Mathf.Max(0f, s) * 20f * g + a * 20f), 0f, 0f);
        }

        // ------------------------------------------------------------------
        //  Регдолл
        // ------------------------------------------------------------------

        public void BecomeRagdoll(Vector3 hitPoint, Vector3 hitDirection, float power)
        {
            if (ragdoll) return;
            ragdoll = true;
            ragdollTime = 0f;
            flinch = 0f;
            if (eyeLight != null) eyeLight.enabled = false;

            if (hitDirection.sqrMagnitude < 0.0001f) hitDirection = -transform.root.forward;
            hitDirection.Normalize();
            power = Mathf.Clamp(power, 0.5f, 2.2f);

            Rigidbody rbHips = AddBody(hips, 8f);
            Rigidbody rbSpine = AddBody(spine, 7f);
            Rigidbody rbChest = AddBody(chest, 12f);
            AddBody(neck, 1.4f);
            AddBody(head, 4.5f);
            AddBody(shoulderL, 2.2f);
            AddBody(shoulderR, 2.2f);
            AddBody(elbowL, 1.8f);
            AddBody(elbowR, 1.8f);
            AddBody(hipL, 5f);
            AddBody(hipR, 5f);
            AddBody(kneeL, 3.8f);
            AddBody(kneeR, 3.8f);

            CharJoint(spine, 20f, 24f, 20f, Vector3.up);
            CharJoint(chest, 22f, 28f, 22f, Vector3.up);
            CharJoint(neck, 28f, 30f, 26f, Vector3.up);
            CharJoint(head, 32f, 34f, 28f, Vector3.up);
            CharJoint(shoulderL, 45f, 72f, 62f, Vector3.down);
            CharJoint(shoulderR, 45f, 72f, 62f, Vector3.down);
            CharJoint(hipL, 32f, 65f, 48f, Vector3.down);
            CharJoint(hipR, 32f, 65f, 48f, Vector3.down);
            HingeAt(elbowL, -112f, 8f);
            HingeAt(elbowR, -112f, 8f);
            HingeAt(kneeL, -6f, 112f);
            HingeAt(kneeR, -6f, 112f);

            var cols = new List<Collider>();
            foreach (var rb in bodies)
            {
                if (rb == null) continue;
                // На узле может быть несколько коллайдеров — игнорируем столкновения между всеми.
                var nodeCols = rb.GetComponents<Collider>();
                for (int c = 0; c < nodeCols.Length; c++)
                    if (nodeCols[c] != null) cols.Add(nodeCols[c]);
            }
            for (int i = 0; i < cols.Count; i++)
                for (int j = i + 1; j < cols.Count; j++)
                    Physics.IgnoreCollision(cols[i], cols[j], true);

            Rigidbody struck = rbChest;
            float best = float.MaxValue;
            foreach (var rb in bodies)
            {
                if (rb == null) continue;
                float d = (rb.transform.position - hitPoint).sqrMagnitude;
                if (d < best) { best = d; struck = rb; }
            }

            foreach (var rb in bodies)
            {
                if (rb == null) continue;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Random.insideUnitSphere * 0.8f;
            }

            float step = 0.5f + gait;
            if (struck != null)
                struck.AddForceAtPosition((hitDirection * (2.4f * power) + Vector3.up * 0.7f) * struck.mass * step,
                    hitPoint, ForceMode.Impulse);
            if (rbChest != null)
                rbChest.AddForce((hitDirection * 1.4f + Vector3.up * 0.4f) * power * step * (rbChest.mass / 12f),
                    ForceMode.Impulse);
            if (rbHips != null)
                rbHips.AddForce((hitDirection * 0.8f + Vector3.up * 0.35f) * power * step * (rbHips.mass / 8f),
                    ForceMode.Impulse);
        }

        private Rigidbody AddBody(Transform node, float mass)
        {
            if (node == null) return null;
            float massScale = Mathf.Pow(Mathf.Max(0.45f, scaleFactor), 3f);
            var rb = node.gameObject.AddComponent<Rigidbody>();
            rb.mass = mass * massScale;
            rb.linearDamping = 0.06f;
            rb.angularDamping = 1.4f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.maxAngularVelocity = 14f;
            rb.maxDepenetrationVelocity = 3f * Mathf.Max(1f, scaleFactor);
            bodies.Add(rb);
            return rb;
        }

        private void CharJoint(Transform child, float twist, float swing1, float swing2, Vector3 axis)
        {
            if (child == null) return;
            var rb = child.GetComponent<Rigidbody>();
            var parentRb = child.parent != null ? child.parent.GetComponent<Rigidbody>() : null;
            if (rb == null || parentRb == null) return;
            var j = child.gameObject.AddComponent<CharacterJoint>();
            j.connectedBody = parentRb;
            j.autoConfigureConnectedAnchor = false;
            j.anchor = Vector3.zero;
            j.connectedAnchor = parentRb.transform.InverseTransformPoint(child.position);
            j.axis = axis;
            j.swingAxis = Vector3.forward;
            j.lowTwistLimit = new SoftJointLimit { limit = -twist };
            j.highTwistLimit = new SoftJointLimit { limit = twist };
            j.swing1Limit = new SoftJointLimit { limit = swing1 };
            j.swing2Limit = new SoftJointLimit { limit = swing2 };
            j.enableProjection = true;
            j.projectionDistance = 0.06f * Mathf.Max(1f, scaleFactor);
            j.projectionAngle = 30f;
            j.enableCollision = false;
            j.enablePreprocessing = true;
        }

        private void HingeAt(Transform child, float min, float max)
        {
            if (child == null) return;
            var rb = child.GetComponent<Rigidbody>();
            var parentRb = child.parent != null ? child.parent.GetComponent<Rigidbody>() : null;
            if (rb == null || parentRb == null) return;
            var j = child.gameObject.AddComponent<HingeJoint>();
            j.connectedBody = parentRb;
            j.autoConfigureConnectedAnchor = false;
            j.anchor = Vector3.zero;
            j.connectedAnchor = parentRb.transform.InverseTransformPoint(child.position);
            j.axis = Vector3.right;
            j.useLimits = true;
            j.limits = new JointLimits { min = min, max = max, bounciness = 0f, bounceMinVelocity = 0f };
            j.enableCollision = false;
            j.enablePreprocessing = true;
        }

        /// <summary>Тело лежит LieSeconds секунд, затем плавно уходит под землю. true — пора удалять объект.</summary>
        public bool TickRagdoll(float dt)
        {
            if (!ragdoll) return false;
            ragdollTime += dt;
            if (ragdollTime < LieSeconds) return false;

            if (freezePos.Count == 0)
            {
                foreach (var rb in bodies)
                {
                    if (rb == null) continue;
                    rb.isKinematic = true;
                    rb.detectCollisions = false;
                    freezePos.Add(rb.transform.position);
                }
            }

            if (ragdollTime >= LieSeconds + SinkSeconds) return true;
            float k = (ragdollTime - LieSeconds) / SinkSeconds;
            float drop = SinkDepth * Mathf.Max(1f, scaleFactor) * k * k;
            for (int i = 0; i < bodies.Count; i++)
            {
                if (bodies[i] == null || i >= freezePos.Count) continue;
                bodies[i].transform.position = freezePos[i] + Vector3.down * drop;
            }
            return false;
        }

        // ------------------------------------------------------------------
        //  Вспомогательные
        // ------------------------------------------------------------------

        private static Transform Node(string name, Transform parent, Vector3 localPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        private static void BoxCol(Transform node, Vector3 center, Vector3 size)
        {
            var col = node.gameObject.AddComponent<BoxCollider>();
            col.center = center;
            col.size = size;
        }

        private static GameObject Prim(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale,
            Material mat, float rx = 0f, float ry = 0f, float rz = 0f)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(rx, ry, rz);
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = mat;
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            return go;
        }

        private static GameObject Cone(Transform parent, string name, Vector3 pos, float radius, float height,
            Material mat, float rx = 0f, float ry = 0f, float rz = 0f)
        {
            var go = WorldMeshes.Cone(name, pos, radius, height, mat, parent);
            go.transform.localRotation = Quaternion.Euler(rx, ry, rz);
            return go;
        }
    }

    /// <summary>Отвалившийся кусок плоти/одежды: летит по инерции, падает на землю, оставляет кровавое пятно и исчезает.</summary>
    public class GoreChunk : MonoBehaviour
    {
        public Vector3 velocity;
        public Vector3 angularVelocity;
        public float halfSize = 0.04f;
        public float life = 12f;

        private bool landed;
        private bool poolSpawned;

        public static void Spawn(Vector3 position, Quaternion rotation, Vector3 scale, Material material, Vector3 outward, float power)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "GoreChunk";
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.position = position;
            go.transform.rotation = rotation;
            go.transform.localScale = scale;
            var rend = go.GetComponent<Renderer>();
            if (rend != null && material != null) rend.sharedMaterial = material;

            var chunk = go.AddComponent<GoreChunk>();
            Vector3 dir = outward.sqrMagnitude > 0.01f ? outward.normalized : Vector3.up;
            power = Mathf.Clamp(power, 0.5f, 2f);
            chunk.velocity = dir * Random.Range(1.4f, 2.8f) * power + Vector3.up * Random.Range(1.5f, 2.7f) + Random.insideUnitSphere * 0.9f;
            chunk.angularVelocity = Random.insideUnitSphere * Random.Range(280f, 640f);
            chunk.halfSize = Mathf.Min(scale.x, Mathf.Min(scale.y, scale.z)) * 0.5f;
            chunk.life = Random.Range(11f, 15f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            life -= dt;
            if (life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            if (landed) return;

            velocity += Vector3.down * 17f * dt;
            transform.position += velocity * dt;
            transform.Rotate(angularVelocity * dt, Space.World);

            float groundY = Game.World != null ? Game.World.Ground(transform.position.x, transform.position.z) : 0f;
            if (transform.position.y - halfSize <= groundY)
            {
                Vector3 p = transform.position;
                p.y = groundY + halfSize * 0.7f;
                transform.position = p;

                if (!poolSpawned)
                {
                    poolSpawned = true;
                    float sz = Mathf.Clamp(Mathf.Max(transform.localScale.x, transform.localScale.z) * 1.1f, 0.08f, 0.42f);
                    Effects.BloodPool(new Vector3(p.x, groundY + 0.02f, p.z), sz);
                }

                if (Mathf.Abs(velocity.y) > 1.8f)
                {
                    velocity = new Vector3(velocity.x * 0.42f, -velocity.y * 0.26f, velocity.z * 0.42f);
                    angularVelocity *= 0.45f;
                }
                else
                {
                    landed = true;
                    velocity = Vector3.zero;
                    angularVelocity = Vector3.zero;
                }
            }
        }
    }
}
