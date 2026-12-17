using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Процедурная модель зомби: гуманоидный скелет из примитивов с одеждой, лицом и светящимися глазами,
    /// процедурная походка (хромота, покачивание, вытянутые руки) и регдолл при смерти.
    /// </summary>
    public class ZombieRig : MonoBehaviour
    {
        private const float LieSeconds = 3.2f;
        private const float SinkSeconds = 1.2f;
        private const float SinkDepth = 1.1f;

        private Transform hips, spine, chest, neck, head;
        private Transform shoulderL, shoulderR, elbowL, elbowR;
        private Transform hipL, hipR, kneeL, kneeR;

        private float hunch = 12f;
        private float timeSeed;
        private float gait;
        private float walkPhase;
        private float attack;
        private float twitch;
        private float twitchTimer = 1.5f;
        private float limpL = 1f, limpR = 1f;
        private float baseRaiseL, baseRaiseR, baseElbowL, baseElbowR, outL, outR;

        private readonly List<Rigidbody> bodies = new List<Rigidbody>();
        private readonly List<Vector3> freezePos = new List<Vector3>();
        private bool ragdoll;
        private float ragdollTime;

        public bool IsRagdoll => ragdoll;

        public static ZombieRig Create(Transform zombieRoot, int seed)
        {
            var go = new GameObject("Rig");
            go.transform.SetParent(zombieRoot, false);
            var rig = go.AddComponent<ZombieRig>();
            rig.Build(seed);
            return rig;
        }

        // ------------------------------------------------------------------
        //  Сборка модели
        // ------------------------------------------------------------------

        private void Build(int seed)
        {
            var rng = new System.Random(seed);
            MaterialLibrary m = Game.Materials;

            int skinIdx = rng.Next(0, 5);
            int shirtIdx = rng.Next(0, 6);
            int pantsIdx = rng.Next(0, 4);
            int shoeIdx = rng.Next(0, 2);
            int hairIdx = rng.Next(0, 3);
            float bulk = 0.93f + (float)rng.NextDouble() * 0.15f;

            Material skin = m.ZombieSkinTone(skinIdx);
            Material skinDark = m.ZombieSkinShade(skinIdx);
            Material shirt = m.ZombieShirt(shirtIdx);
            Material pants = m.ZombiePants(pantsIdx);
            Material shoe = m.ZombieShoe(shoeIdx);
            Material hair = m.ZombieHair(hairIdx);
            Material blood = m.Blood;
            Material wound = m.ZombieWound;
            Material bone = m.ZombieBone;
            Material cavity = m.ZombieMouth;
            Material eyeMat = m.ZombieEye;

            hunch = 9f + (float)rng.NextDouble() * 10f;
            timeSeed = (float)rng.NextDouble() * 20f;
            limpL = 1f; limpR = 1f;
            if (rng.NextDouble() < 0.38)
            {
                if (rng.NextDouble() < 0.5) limpL = 0.5f; else limpR = 0.5f;
            }
            baseRaiseL = 56f + (float)rng.NextDouble() * 22f;
            baseRaiseR = 56f + (float)rng.NextDouble() * 22f;
            if (rng.NextDouble() < 0.35)
            {
                if (rng.NextDouble() < 0.5) baseRaiseL = 24f + (float)rng.NextDouble() * 20f;
                else baseRaiseR = 24f + (float)rng.NextDouble() * 20f;
            }
            baseElbowL = 14f + (float)rng.NextDouble() * 20f;
            baseElbowR = 14f + (float)rng.NextDouble() * 20f;
            outL = 7f + (float)rng.NextDouble() * 8f;
            outR = 7f + (float)rng.NextDouble() * 8f;

            // --- скелет ---
            hips = Node("Hips", transform, new Vector3(0f, 0.98f, 0f));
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
            BoxCol(hips, new Vector3(0f, -0.03f, 0f), new Vector3(0.34f * bulk, 0.21f, 0.24f * bulk));
            BoxCol(spine, new Vector3(0f, 0.10f, 0f), new Vector3(0.31f * bulk, 0.22f, 0.22f * bulk));
            BoxCol(chest, new Vector3(0f, 0.13f, 0f), new Vector3(0.43f * bulk, 0.30f, 0.26f * bulk));
            BoxCol(neck, new Vector3(0f, 0.04f, 0.01f), new Vector3(0.12f, 0.11f, 0.12f));
            var headCol = head.gameObject.AddComponent<SphereCollider>();
            headCol.center = new Vector3(0f, 0.125f, 0.01f);
            headCol.radius = 0.11f;
            BoxCol(shoulderL, new Vector3(0f, -0.15f, 0f), new Vector3(0.12f * bulk, 0.31f, 0.13f * bulk));
            BoxCol(shoulderR, new Vector3(0f, -0.15f, 0f), new Vector3(0.12f * bulk, 0.31f, 0.13f * bulk));
            BoxCol(elbowL, new Vector3(0f, -0.17f, 0f), new Vector3(0.105f * bulk, 0.35f, 0.10f * bulk));
            BoxCol(elbowR, new Vector3(0f, -0.17f, 0f), new Vector3(0.105f * bulk, 0.35f, 0.10f * bulk));
            BoxCol(hipL, new Vector3(0f, -0.215f, 0f), new Vector3(0.16f * bulk, 0.44f, 0.17f * bulk));
            BoxCol(hipR, new Vector3(0f, -0.215f, 0f), new Vector3(0.16f * bulk, 0.44f, 0.17f * bulk));
            BoxCol(kneeL, new Vector3(0f, -0.20f, 0.03f), new Vector3(0.13f * bulk, 0.44f, 0.30f * bulk));
            BoxCol(kneeR, new Vector3(0f, -0.20f, 0.03f), new Vector3(0.13f * bulk, 0.44f, 0.30f * bulk));

            // --- таз и пояс ---
            Prim(hips, PrimitiveType.Cube, "Pelvis", new Vector3(0f, -0.03f, 0f), new Vector3(0.335f * bulk, 0.195f, 0.235f * bulk), pants);
            Prim(hips, PrimitiveType.Cube, "Belt", new Vector3(0f, 0.075f, 0f), new Vector3(0.355f * bulk, 0.055f, 0.255f * bulk), m.ZombieBelt);
            Prim(hips, PrimitiveType.Cube, "Buckle", new Vector3(0f, 0.075f, 0.13f * bulk), new Vector3(0.05f, 0.045f, 0.02f), m.DarkMetal);

            // --- живот: рваная рубаха или голая кожа с раной и рёбрами ---
            bool openBelly = rng.NextDouble() < 0.6;
            Prim(spine, PrimitiveType.Cube, "Belly", new Vector3(0f, 0.10f, 0f), new Vector3(0.30f * bulk, 0.21f, 0.215f * bulk), openBelly ? skin : shirt);
            Prim(spine, PrimitiveType.Cube, "BellyWound", new Vector3(0.03f, 0.10f, 0.108f * bulk), new Vector3(0.12f, 0.10f, 0.014f), wound, false, 0f, 0f, -14f);
            Prim(spine, PrimitiveType.Cube, "Rib1", new Vector3(0.03f, 0.122f, 0.117f * bulk), new Vector3(0.085f, 0.014f, 0.012f), bone, false, 0f, 0f, 12f);
            Prim(spine, PrimitiveType.Cube, "Rib2", new Vector3(0.03f, 0.094f, 0.117f * bulk), new Vector3(0.072f, 0.013f, 0.012f), bone, false, 0f, 0f, 12f);
            Prim(spine, PrimitiveType.Cube, "BellyBlood", new Vector3(-0.05f, 0.055f, 0.109f * bulk), new Vector3(0.07f, 0.06f, 0.01f), blood, false, 0f, 0f, 25f);

            // --- грудь ---
            Prim(chest, PrimitiveType.Cube, "ChestMesh", new Vector3(0f, 0.13f, 0f), new Vector3(0.42f * bulk, 0.29f, 0.25f * bulk), shirt);
            Prim(chest, PrimitiveType.Sphere, "BackHump", new Vector3(0f, 0.225f, -0.075f * bulk), new Vector3(0.37f * bulk, 0.2f, 0.2f), shirt);
            Prim(chest, PrimitiveType.Cube, "Collar", new Vector3(0f, 0.283f, 0.005f), new Vector3(0.23f, 0.045f, 0.205f * bulk), shirt);
            Prim(chest, PrimitiveType.Cube, "NeckOpening", new Vector3(0f, 0.245f, 0.124f * bulk), new Vector3(0.1f, 0.065f, 0.012f), skinDark);
            // прореха на груди
            Prim(chest, PrimitiveType.Cube, "ChestTear", new Vector3(-0.1f * bulk, 0.1f, 0.124f * bulk), new Vector3(0.085f, 0.095f, 0.012f), skin, false, 0f, 0f, 18f);
            Prim(chest, PrimitiveType.Cube, "ChestBlood", new Vector3(0.1f * bulk, 0.16f, 0.124f * bulk), new Vector3(0.08f, 0.07f, 0.012f), blood, false, 0f, 0f, -25f);
            Prim(chest, PrimitiveType.Cube, "ChestBlood2", new Vector3(0.04f, 0.06f, 0.127f * bulk), new Vector3(0.05f, 0.05f, 0.012f), blood, false, 0f, 0f, 10f);

            // --- шея ---
            Prim(neck, PrimitiveType.Cylinder, "NeckMesh", new Vector3(0f, 0.035f, 0.006f), new Vector3(0.105f, 0.055f, 0.105f), skinDark);

            // --- голова ---
            Prim(head, PrimitiveType.Sphere, "Skull", new Vector3(0f, 0.125f, 0f), new Vector3(0.215f, 0.245f, 0.225f), skin);
            Prim(head, PrimitiveType.Cube, "Jaw", new Vector3(0f, 0.038f, 0.032f), new Vector3(0.145f, 0.075f, 0.155f), skinDark, false, 6f, 0f, 0f);
            Prim(head, PrimitiveType.Cube, "MouthCavity", new Vector3(0f, 0.072f, 0.103f), new Vector3(0.105f, 0.062f, 0.05f), cavity, false, -4f, 0f, 0f);
            Prim(head, PrimitiveType.Cube, "TeethUpper", new Vector3(0f, 0.098f, 0.122f), new Vector3(0.09f, 0.016f, 0.018f), bone);
            Prim(head, PrimitiveType.Cube, "TeethLower", new Vector3(0f, 0.057f, 0.118f), new Vector3(0.078f, 0.015f, 0.018f), bone);
            Prim(head, PrimitiveType.Cube, "Brow", new Vector3(0f, 0.165f, 0.093f), new Vector3(0.182f, 0.034f, 0.06f), skinDark, false, -13f, 0f, 0f);
            Prim(head, PrimitiveType.Cube, "Nose", new Vector3(0f, 0.12f, 0.108f), new Vector3(0.04f, 0.072f, 0.055f), skinDark, false, 20f, 0f, 0f);
            Prim(head, PrimitiveType.Cube, "CheekL", new Vector3(-0.07f, 0.098f, 0.062f), new Vector3(0.05f, 0.055f, 0.07f), skin, false, 0f, 18f, 0f);
            Prim(head, PrimitiveType.Cube, "CheekR", new Vector3(0.07f, 0.098f, 0.062f), new Vector3(0.05f, 0.055f, 0.07f), skin, false, 0f, -18f, 0f);
            Prim(head, PrimitiveType.Cube, "EarL", new Vector3(-0.108f, 0.132f, -0.005f), new Vector3(0.026f, 0.065f, 0.045f), skinDark);
            Prim(head, PrimitiveType.Cube, "EarR", new Vector3(0.108f, 0.132f, -0.005f), new Vector3(0.026f, 0.065f, 0.045f), skinDark);
            Prim(head, PrimitiveType.Sphere, "SocketL", new Vector3(-0.05f, 0.139f, 0.088f), new Vector3(0.068f, 0.054f, 0.05f), cavity);
            Prim(head, PrimitiveType.Sphere, "SocketR", new Vector3(0.05f, 0.139f, 0.088f), new Vector3(0.068f, 0.054f, 0.05f), cavity);
            Prim(head, PrimitiveType.Sphere, "EyeL", new Vector3(-0.05f, 0.139f, 0.105f), Vector3.one * 0.037f, eyeMat);
            Prim(head, PrimitiveType.Sphere, "EyeR", new Vector3(0.05f, 0.139f, 0.105f), Vector3.one * 0.037f, eyeMat);
            if (rng.NextDouble() < 0.72)
                Prim(head, PrimitiveType.Sphere, "Hair", new Vector3(0f, 0.19f, -0.028f), new Vector3(0.205f, 0.1f, 0.205f), hair);
            Prim(head, PrimitiveType.Cube, "MouthBlood", new Vector3(0.022f, 0.048f, 0.112f), new Vector3(0.05f, 0.055f, 0.014f), blood, false, 0f, 0f, 15f);
            if (rng.NextDouble() < 0.4)
                Prim(head, PrimitiveType.Cube, "HeadWound", new Vector3(-0.065f, 0.185f, 0.055f), new Vector3(0.055f, 0.03f, 0.045f), wound, false, 20f, 0f, 25f);

            // слабое жёлтое свечение около глаз (заметно в темноте, не слепит днём)
            var glowGo = new GameObject("EyeGlow");
            glowGo.transform.SetParent(head, false);
            glowGo.transform.localPosition = new Vector3(0f, 0.14f, 0.2f);
            var glow = glowGo.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, 0.78f, 0.32f);
            glow.intensity = 0.55f;
            glow.range = 2.2f;
            glow.shadows = LightShadows.None;

            // --- руки ---
            Arm(shoulderL, elbowL, -1f, bulk, skin, skinDark, shirt, rng);
            Arm(shoulderR, elbowR, 1f, bulk, skin, skinDark, shirt, rng);

            // --- ноги ---
            Leg(hipL, kneeL, bulk, pants, skin, skinDark, shoe, rng);
            Leg(hipR, kneeR, bulk, pants, skin, skinDark, shoe, rng);

            // стартовая поза
            ApplyPose(0f);
        }

        private void Arm(Transform shoulder, Transform elbow, float side, float bulk,
            Material skin, Material skinDark, Material shirt, System.Random rng)
        {
            // плечо: обрывок рукава и голая рука
            Prim(shoulder, PrimitiveType.Sphere, "ShoulderCap", new Vector3(0f, -0.015f, 0f), new Vector3(0.155f * bulk, 0.15f, 0.155f * bulk), shirt);
            Prim(shoulder, PrimitiveType.Cube, "Sleeve", new Vector3(0f, -0.09f, 0f), new Vector3(0.135f * bulk, 0.13f, 0.14f * bulk), shirt);
            Prim(shoulder, PrimitiveType.Cube, "UpperArm", new Vector3(0f, -0.2f, 0f), new Vector3(0.108f * bulk, 0.22f, 0.112f * bulk), skin);
            if (rng.NextDouble() < 0.5)
                Prim(shoulder, PrimitiveType.Cube, "ArmWound", new Vector3(side * 0.05f * bulk, -0.2f, 0.01f), new Vector3(0.014f, 0.08f, 0.06f), m_blood(), true, 0f, 0f, side * 12f);
            // предплечье и кисть
            Prim(elbow, PrimitiveType.Cube, "Forearm", new Vector3(0f, -0.13f, 0f), new Vector3(0.094f * bulk, 0.27f, 0.098f * bulk), skin);
            Prim(elbow, PrimitiveType.Cube, "ForearmWound", new Vector3(side * 0.02f, -0.16f, 0.046f * bulk), new Vector3(0.05f, 0.07f, 0.014f), m_blood(), true);
            Prim(elbow, PrimitiveType.Cube, "Palm", new Vector3(0f, -0.33f, 0.005f), new Vector3(0.088f * bulk, 0.11f, 0.048f), skinDark);
            Prim(elbow, PrimitiveType.Cube, "Fingers", new Vector3(0f, -0.415f, 0.028f), new Vector3(0.082f * bulk, 0.085f, 0.036f), skin, true, 24f, 0f, 0f);
            Prim(elbow, PrimitiveType.Cube, "Thumb", new Vector3(-side * 0.052f * bulk, -0.355f, 0.032f), new Vector3(0.028f, 0.062f, 0.03f), skin, true, 15f, 0f, side * 28f);
        }

        private void Leg(Transform hip, Transform knee, float bulk, Material pants, Material skin, Material skinDark, Material shoe, System.Random rng)
        {
            bool torn = rng.NextDouble() < 0.45;
            Prim(hip, PrimitiveType.Cube, "Thigh", new Vector3(0f, -0.21f, 0f), new Vector3(0.15f * bulk, 0.43f, 0.16f * bulk), torn ? skin : pants);
            Prim(hip, PrimitiveType.Cube, "Pocket", new Vector3(0.075f * bulk, -0.1f, 0f), new Vector3(0.02f, 0.1f, 0.11f), pants);
            // голень; у половины зомби штанина порвана и видна кожа
            bool bareShin = rng.NextDouble() < 0.5;
            Prim(knee, PrimitiveType.Cube, "Shin", new Vector3(0f, -0.2f, 0f), new Vector3(0.128f * bulk, 0.41f, 0.135f * bulk), bareShin ? skin : pants);
            if (bareShin)
                Prim(knee, PrimitiveType.Cube, "ShinRag", new Vector3(0f, -0.055f, 0f), new Vector3(0.14f * bulk, 0.12f, 0.146f * bulk), pants);
            Prim(knee, PrimitiveType.Cube, "Foot", new Vector3(0f, -0.415f, 0.062f), new Vector3(0.12f * bulk, 0.085f, 0.25f), shoe);
            Prim(knee, PrimitiveType.Cube, "Sole", new Vector3(0f, -0.452f, 0.062f), new Vector3(0.128f * bulk, 0.022f, 0.258f), skinDark);
        }

        private Material m_blood() => Game.Materials.Blood;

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
            gait = Mathf.MoveTowards(gait, Mathf.Clamp01(speed / 1.7f), dt * 3.5f);
            walkPhase += dt * (0.9f + speed * 4.3f);
            attack = Mathf.MoveTowards(attack, 0f, dt * 2.9f);

            twitchTimer -= dt;
            if (twitchTimer <= 0f)
            {
                twitchTimer = Random.Range(1.3f, 4.2f);
                twitch = 1f;
            }
            twitch = Mathf.MoveTowards(twitch, 0f, dt * 3.2f);

            ApplyPose(time);
        }

        private void ApplyPose(float time)
        {
            float s = Mathf.Sin(walkPhase);
            float c = Mathf.Cos(walkPhase);
            float stride = 25f * gait;
            float thighL = -s * stride * limpL;
            float thighR = s * stride * limpR;
            float kneeAL = 6f + Mathf.Max(0f, c) * 36f * gait * limpL;
            float kneeAR = 6f + Mathf.Max(0f, -c) * 36f * gait * limpR;

            float swayPhase = s * gait;
            float roll = swayPhase * 3.4f + Mathf.Sin(time * 1.25f + timeSeed) * 1.6f
                + (limpR < 1f ? 2.4f : limpL < 1f ? -2.4f : 0f);
            float bob = -0.022f * gait * Mathf.Abs(s);
            float lunge = attack * 0.08f;
            transform.localPosition = new Vector3(swayPhase * 0.018f, bob, lunge);
            transform.localRotation = Quaternion.Euler(0f, 0f, roll * 0.55f);

            float breathe = Mathf.Sin(time * 1.4f + timeSeed * 3f);
            float jerk = twitch * Mathf.Sin(time * 44f + timeSeed * 7f);
            float a = attack;

            hips.localRotation = Quaternion.Euler(1.5f + a * 4f, -s * 5f * gait, roll * 0.5f);
            spine.localRotation = Quaternion.Euler(hunch * 0.55f + breathe * 0.8f + jerk * 1.4f + a * 5f, s * 4f * gait, -roll * 0.3f);
            chest.localRotation = Quaternion.Euler(hunch * 0.55f + breathe * 1.1f + jerk * 1.2f + a * 6f, s * 7f * gait + jerk * 2f, -roll * 0.25f);
            neck.localRotation = Quaternion.Euler(hunch * 0.8f + a * 6f, jerk * 8f, jerk * 4f + Mathf.Sin(time * 0.9f + timeSeed) * 3f);
            head.localRotation = Quaternion.Euler(-hunch * 0.85f - a * 6f + Mathf.Sin(time * 1.7f + timeSeed) * 3f,
                Mathf.Sin(time * 0.7f + timeSeed) * 6f + jerk * 6f,
                Mathf.Sin(time * 1.1f + timeSeed) * 5f + jerk * 5f);

            hipL.localRotation = Quaternion.Euler(thighL, 0f, 0f);
            hipR.localRotation = Quaternion.Euler(thighR, 0f, 0f);
            kneeL.localRotation = Quaternion.Euler(kneeAL, 0f, 0f);
            kneeR.localRotation = Quaternion.Euler(kneeAR, 0f, 0f);

            float armWaveL = Mathf.Sin(walkPhase + 0.7f) * (4.5f * gait + 1.6f) + breathe * 1.5f;
            float armWaveR = Mathf.Sin(walkPhase - 0.4f) * (4.5f * gait + 1.6f) - breathe * 1.3f;
            float reachL = baseRaiseL + armWaveL + a * 24f + jerk * 5f;
            float reachR = baseRaiseR + armWaveR + a * 24f - jerk * 5f;
            float elbowAL = baseElbowL + 5f * gait * Mathf.Sin(walkPhase + 1.2f) + a * 22f;
            float elbowAR = baseElbowR + 5f * gait * Mathf.Sin(walkPhase + 0.5f) + a * 22f;

            shoulderL.localRotation = Quaternion.Euler(-reachL, 0f, -outL);
            shoulderR.localRotation = Quaternion.Euler(-reachR, 0f, outR);
            elbowL.localRotation = Quaternion.Euler(-elbowAL, 0f, 0f);
            elbowR.localRotation = Quaternion.Euler(-elbowAR, 0f, 0f);
        }

        // ------------------------------------------------------------------
        //  Регдолл
        // ------------------------------------------------------------------

        public void BecomeRagdoll(Vector3 hitPoint, Vector3 hitDirection, float power)
        {
            if (ragdoll) return;
            ragdoll = true;
            ragdollTime = 0f;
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
                var col = rb.GetComponent<Collider>();
                if (col != null) cols.Add(col);
            }
            for (int i = 0; i < cols.Count; i++)
                for (int j = i + 1; j < cols.Count; j++)
                    Physics.IgnoreCollision(cols[i], cols[j], true);

            Rigidbody struck = rbChest;
            float best = float.MaxValue;
            foreach (var rb in bodies)
            {
                float d = (rb.transform.position - hitPoint).sqrMagnitude;
                if (d < best) { best = d; struck = rb; }
            }

            foreach (var rb in bodies)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Random.insideUnitSphere * 0.8f;
            }

            float step = 0.5f + gait;
            struck.AddForceAtPosition((hitDirection * (2.4f * power) + Vector3.up * 0.7f) * struck.mass * step, hitPoint, ForceMode.Impulse);
            rbChest.AddForce((hitDirection * 1.4f + Vector3.up * 0.4f) * power * step, ForceMode.Impulse);
            rbHips.AddForce((hitDirection * 0.8f + Vector3.up * 0.35f) * power * step, ForceMode.Impulse);
        }

        private Rigidbody AddBody(Transform node, float mass)
        {
            var rb = node.gameObject.AddComponent<Rigidbody>();
            rb.mass = mass;
            rb.linearDamping = 0.06f;
            rb.angularDamping = 1.4f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.maxAngularVelocity = 14f;
            rb.maxDepenetrationVelocity = 3f;
            bodies.Add(rb);
            return rb;
        }

        private void CharJoint(Transform child, float twist, float swing1, float swing2, Vector3 axis)
        {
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
            j.projectionDistance = 0.06f;
            j.projectionAngle = 30f;
            j.enableCollision = false;
            j.enablePreprocessing = true;
        }

        private void HingeAt(Transform child, float min, float max)
        {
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
                    rb.isKinematic = true;
                    rb.detectCollisions = false;
                    freezePos.Add(rb.transform.position);
                }
            }

            if (ragdollTime >= LieSeconds + SinkSeconds) return true;
            float k = (ragdollTime - LieSeconds) / SinkSeconds;
            float drop = SinkDepth * k * k;
            for (int i = 0; i < bodies.Count; i++)
                bodies[i].transform.position = freezePos[i] + Vector3.down * drop;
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
            Material mat, bool unused = false, float rx = 0f, float ry = 0f, float rz = 0f)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(rx, ry, rz);
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            return go;
        }
    }
}
