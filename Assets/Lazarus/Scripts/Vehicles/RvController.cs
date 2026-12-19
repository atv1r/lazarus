using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace Lazarus
{
    /// <summary>
    /// Управление домом на колёсах: плавный разгон, руль, вращение колёс, подвеска и покачивание кузова,
    /// перевозка игрока (за рулём, на пассажирском месте, пешком внутри и на крыше), наезд на зомби с уроном.
    /// </summary>
    public class RvController : MonoBehaviour
    {
        public static RvController Instance { get; private set; }

        /// <summary>Игрок сидит в доме на колёсах (за рулём или пассажиром).</summary>
        public static bool PlayerSeated => Instance != null && Instance.seatedSeat != null;
        public static bool DriverSeated => Instance != null && Instance.seatedSeat != null && Instance.seatedSeat.kind == RvSeatKind.Driver;

        /// <summary>Игрок внутри дома на колёсах, а окна заколочены досками — зомби до него не дотянутся.</summary>
        public static bool PlayerProtected =>
            Instance != null && Instance.IsPlayerAboard && Instance.Upgrades != null &&
            Instance.Upgrades.Has(RvUpgradeKind.WindowBoards);

        // --- Ссылки на части модели (заполняет RvBuilder) ---
        public Transform body;
        public RvSeat driverSeat;
        public RvSeat passengerSeat;
        public RvUpgrades Upgrades { get; private set; }
        public Transform wheelFL, wheelFR, spinFL, spinFR, spinRL, spinRR;
        public Transform steeringWheel;
        public Transform bullBarVisual, boardsVisual, chainsawVisual, chainsawBar, chainsawSprocket;

        // --- Характеристики ---
        public float maxForwardSpeed = 8.5f;
        public float maxReverseSpeed = 3.4f;
        public float acceleration = 2.8f;
        public float brakeDeceleration = 7.5f;
        public float coastDeceleration = 1.3f;
        public float maxSteerAngle = 30f;
        public float steerSpeed = 60f;
        public float wheelBase = 6.9f;
        public float trackWidth = 2.72f;
        public float wheelRadius = 0.54f;
        public float frontAxleZ = 3.65f;
        public float rearAxleZ = -3.25f;

        public float CurrentSpeed => speed;
        public bool IsPlayerAboard { get; private set; }

        private RvSeat seatedSeat;
        private float speed;
        private float steer;
        private float yaw;
        private float groundY;
        private float groundYVel;
        private float terrainPitch;
        private float terrainRoll;
        private float leanPitch;
        private float leanRoll;
        private float suspensionOffset;
        private float suspensionVelocity;
        private float wheelSpin;
        private float prevSpeed;
        private float lastYawRate;
        private float chainsawAngle;
        private int enteredFrame = -1;
        private float lookYaw;
        private float lookPitch;
        private Quaternion steerWheelBase = Quaternion.identity;

        private Matrix4x4 prevLocalToWorld = Matrix4x4.identity;
        private Matrix4x4 prevWorldToLocal = Matrix4x4.identity;
        private float prevYaw;
        private bool hasPrev;

        private readonly Collider[] overlapBuffer = new Collider[128];
        private readonly Collider[] blockedBuffer = new Collider[96];
        private readonly HashSet<Zombie> ramSeen = new HashSet<Zombie>();
        private readonly Dictionary<int, float> ramCooldown = new Dictionary<int, float>();
        private readonly Dictionary<int, float> sawCooldown = new Dictionary<int, float>();

        private void Awake()
        {
            Instance = this;
            Game.Rv = this;
            Upgrades = GetComponent<RvUpgrades>();
            if (Upgrades != null) Upgrades.Controller = this;
            yaw = transform.eulerAngles.y;
            prevYaw = yaw;

            // Дом на колёсах — динамическое препятствие для навигации: зомби не проходят сквозь корпус
            // и не заходят внутрь, даже когда машина отъехала от места стоянки.
            NavMeshObstacle obstacle = GetComponent<NavMeshObstacle>();
            if (obstacle == null) obstacle = gameObject.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.center = new Vector3(0f, 2.05f, -0.03f);
            obstacle.size = new Vector3(3.74f, 4.16f, 10.6f);
            obstacle.carving = true;
            obstacle.carveOnlyStationary = false;
        }

        private void Start()
        {
            if (steeringWheel != null) steerWheelBase = steeringWheel.localRotation;
            RefreshUpgrades();
            SampleGroundPose(true);
            ApplyRootPose();
            ApplyWheelPose();
            hasPrev = false;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (Game.Rv == this) Game.Rv = null;
        }

        public void RefreshUpgrades()
        {
            bool bull = Upgrades != null && Upgrades.Has(RvUpgradeKind.BullBar);
            bool boards = Upgrades != null && Upgrades.Has(RvUpgradeKind.WindowBoards);
            bool saw = Upgrades != null && Upgrades.Has(RvUpgradeKind.Chainsaw);
            if (bullBarVisual != null) bullBarVisual.gameObject.SetActive(bull);
            if (boardsVisual != null) boardsVisual.gameObject.SetActive(boards);
            if (chainsawVisual != null) chainsawVisual.gameObject.SetActive(saw);
        }

        // =====================================================================
        //  Посадка / высадка
        // =====================================================================

        public void TrySeat(RvSeat seat)
        {
            if (seat == null || seat.Occupied || seatedSeat != null) return;
            if (Game.Player == null || Game.Player.health == null || Game.Player.health.IsDead) return;

            seatedSeat = seat;
            seat.Occupied = true;
            enteredFrame = Time.frameCount;
            lookYaw = 0f;
            lookPitch = 0f;
            Game.Player.SetControlEnabled(false);
            SnapSeatedPlayer();
            IsPlayerAboard = true;

            if (seat.kind == RvSeatKind.Driver)
                Game.Message("Дом на колёсах: W/S — вперёд и назад, A/D — руль, Пробел — тормоз, E — выйти.");
            else
                Game.Message("Пассажирское место дома на колёсах. E — выйти.");
        }

        public void ExitSeat()
        {
            if (seatedSeat == null) return;
            if (Mathf.Abs(speed) > 1.0f)
            {
                Game.Message("Останови дом на колёсах, чтобы выйти.");
                return;
            }

            RvSeat seat = seatedSeat;
            seatedSeat = null;
            seat.Occupied = false;
            enteredFrame = Time.frameCount;

            if (Game.Player != null)
            {
                // Выходим внутрь салона, в свободное место на полу кабины перед своим сиденьем.
                // Высота берётся из локальной точки (пол кабины), без привязки к рельефу под машиной.
                Transform frame = body != null ? body : transform;
                Vector3 exitWorld = frame.TransformPoint(seat.exitLocal);
                float exitYaw = transform.eulerAngles.y + seat.exitYawOffset;
                Game.Player.Teleport(exitWorld, exitYaw, 0f);
                Game.Player.SetControlEnabled(true);
            }

            speed = 0f;
            steer = 0f;
            lookYaw = 0f;
            lookPitch = 0f;
            IsPlayerAboard = false;
        }

        private void SnapSeatedPlayer()
        {
            if (Game.Player == null || seatedSeat == null) return;
            Vector3 eye = seatedSeat.transform.position + Vector3.up * seatedSeat.eyeOffset.y +
                          transform.forward * seatedSeat.eyeOffset.z;
            float yaw = transform.eulerAngles.y + seatedSeat.eyeOffset.x;
            Vector3 rootPos = eye - Quaternion.Euler(0f, yaw, 0f) * FirstPersonController.EyeLocalOffset;
            Game.Player.Teleport(rootPos, yaw, 0f);
            if (Game.Player.viewCamera != null)
            {
                Game.Player.viewCamera.transform.localPosition = FirstPersonController.EyeLocalOffset;
                Game.Player.viewCamera.transform.localRotation = Quaternion.Euler(lookPitch, lookYaw, 0f);
            }
        }

        private void UpdateSeatedLook(float dt)
        {
            if (seatedSeat == null) return;
            var mouse = Mouse.current;
            if (mouse == null || Cursor.lockState != CursorLockMode.Locked)
            {
                lookYaw = Mathf.LerpAngle(lookYaw, 0f, 1f - Mathf.Exp(-6f * dt));
                lookPitch = Mathf.LerpAngle(lookPitch, 0f, 1f - Mathf.Exp(-6f * dt));
                return;
            }
            Vector2 delta = mouse.delta.ReadValue();
            float sens = Game.Player != null ? Game.Player.mouseSensitivity * Game.Player.aimSensitivity : 0.09f;
            lookYaw = Mathf.Clamp(lookYaw + delta.x * sens, -115f, 115f);
            lookPitch = Mathf.Clamp(lookPitch - delta.y * sens, -55f, 55f);
        }

        // =====================================================================
        //  Кадр
        // =====================================================================

        private void LateUpdate()
        {
            if (Instance != this) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (dt > 0.1f) dt = 0.1f;

            var keyboard = Keyboard.current;
            if (seatedSeat != null && keyboard != null && keyboard.eKey.wasPressedThisFrame &&
                Time.frameCount != enteredFrame)
            {
                ExitSeat();
            }

            UpdateDriving(dt, keyboard);
            UpdateSuspension(dt);
            ApplyRootPose();
            ApplyWheelPose();
            UpdateChainsawVisual(dt);
            UpdateSeatedLook(dt);
            CarryAndSeatPlayer();
            HandleRam(dt);
            UpdatePrompt();
            UpdateAboardState();

            prevLocalToWorld = transform.localToWorldMatrix;
            prevWorldToLocal = transform.worldToLocalMatrix;
            prevYaw = yaw;
            hasPrev = true;
            prevSpeed = speed;
        }

        private void UpdateDriving(float dt, Keyboard keyboard)
        {
            bool driver = DriverSeated && !RvUpgradeUI.IsOpen && !WorkbenchUI.IsOpen && !RouletteUI.IsOpen && !ClothingUI.IsOpen && !WeaponModShopUI.IsOpen;

            float throttle = 0f;
            float steerInput = 0f;
            if (driver && keyboard != null)
            {
                throttle = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                steerInput = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            }

            // Плавный разгон и торможение.
            float targetSpeed = throttle > 0.01f ? maxForwardSpeed : throttle < -0.01f ? -maxReverseSpeed : 0f;
            if (Mathf.Abs(throttle) > 0.01f)
            {
                bool opposing = Mathf.Abs(speed) > 0.05f && Mathf.Sign(throttle) != Mathf.Sign(speed);
                if (opposing)
                {
                    speed = Mathf.MoveTowards(speed, targetSpeed, brakeDeceleration * dt);
                }
                else
                {
                    float max = Mathf.Abs(targetSpeed);
                    float accel = acceleration * Mathf.Lerp(1f, 0.35f, Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(0.1f, max)));
                    speed = Mathf.MoveTowards(speed, targetSpeed, accel * dt);
                }
            }
            else
            {
                speed = Mathf.MoveTowards(speed, 0f, (coastDeceleration + Mathf.Abs(speed) * 0.22f) * dt);
            }

            if (driver && keyboard != null && keyboard.spaceKey.isPressed)
                speed = Mathf.MoveTowards(speed, 0f, 14f * dt);

            // Руль.
            float targetSteer = steerInput * maxSteerAngle;
            if (Mathf.Abs(steerInput) > 0.01f)
                steer = Mathf.MoveTowards(steer, targetSteer, steerSpeed * dt);
            else
                steer = Mathf.MoveTowards(steer, 0f, steerSpeed * 1.6f * dt);

            float yawBeforeTurn = yaw;
            lastYawRate = 0f;
            if (Mathf.Abs(speed) > 0.05f)
            {
                float yawRate = (speed / wheelBase) * Mathf.Tan(steer * Mathf.Deg2Rad) * Mathf.Rad2Deg;
                lastYawRate = yawRate;
                yaw += yawRate * dt;
            }

            // Перемещение с проверкой препятствий (дома, деревья, стены ангара): проверяем габарит
            // корпуса в новой точке, а не луч-сферу, чтобы машина не втягивалась в стены.
            if (Mathf.Abs(speed) > 0.001f)
            {
                Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                Vector3 pos = transform.position;
                float step = speed * dt;
                Vector3 candidate = pos + new Vector3(forward.x, 0f, forward.z) * step;
                float bound = (Game.Player != null ? Game.Player.bound : 340f) - 6f;
                candidate.x = Mathf.Clamp(candidate.x, -bound, bound);
                candidate.z = Mathf.Clamp(candidate.z, -bound, bound);
                if (BlockedAt(candidate, yaw))
                {
                    yaw = yawBeforeTurn;
                    lastYawRate = 0f;
                    speed = -speed * 0.08f;
                    if (Mathf.Abs(speed) < 0.15f) speed = 0f;
                    suspensionVelocity -= 0.45f;
                }
                else
                {
                    transform.position = new Vector3(candidate.x, transform.position.y, candidate.z);
                }
            }

            // Покачивание кузова от ускорения и поворотов.
            float accelValue = dt > 0.0001f ? (speed - prevSpeed) / dt : 0f;
            float targetLeanPitch = Mathf.Clamp(-accelValue * 0.42f, -3.5f, 3.5f);
            float lateral = (speed * lastYawRate) * Mathf.Deg2Rad; // м/с²
            float targetLeanRoll = Mathf.Clamp(lateral * 0.28f, -4f, 4f);
            float k = 1f - Mathf.Exp(-6f * dt);
            leanPitch = Mathf.Lerp(leanPitch, targetLeanPitch, k);
            leanRoll = Mathf.Lerp(leanRoll, targetLeanRoll, k);
        }

        /// <summary>Перекрыт ли габарит корпуса в точке candidate при повороте testYaw (дома, стены, деревья, лагерь).</summary>
        private bool BlockedAt(Vector3 candidate, float testYaw)
        {
            Vector3 center = new Vector3(candidate.x, transform.position.y + 2.25f, candidate.z);
            Quaternion rot = Quaternion.Euler(0f, testYaw, 0f);
            // Полугабариты: ширина с молдингами, высота от бампера до крыши, длина от заднего бампера до кенгурятника.
            Vector3 half = new Vector3(1.84f, 1.93f, 5.42f);
            int count = Physics.OverlapBoxNonAlloc(center, half, blockedBuffer, rot, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider col = blockedBuffer[i];
                if (col == null || col.isTrigger) continue;
                if (col.transform.IsChildOf(transform)) continue;
                if (col.GetComponentInParent<RvController>() == this) continue;
                if (col.GetComponentInParent<WorldTerrain.TerrainSurface>() != null) continue;
                if (col.GetComponentInParent<Zombie>() != null) continue;
                if (col.GetComponentInParent<FirstPersonController>() != null) continue;
                if (col.GetComponentInParent<LootCase>() != null) continue;
                if (col.GetComponentInParent<WeaponPickup>() != null) continue;
                if (col.GetComponentInParent<ScrapPickup>() != null) continue;
                return true;
            }
            return false;
        }

        private float SampleGround(float x, float z)
        {
            if (Game.World != null) return Game.World.Ground(x, z);
            return Game.Terrain != null ? Game.Terrain.GetHeight(x, z) : 0f;
        }

        private void SampleGroundPose(bool instant)
        {
            Quaternion flat = Quaternion.Euler(0f, yaw, 0f);
            Vector3 forward = flat * Vector3.forward;
            Vector3 right = flat * Vector3.right;
            Vector3 c = new Vector3(transform.position.x, 0f, transform.position.z);

            float hFL = SampleGround((c + forward * frontAxleZ - right * (trackWidth * 0.5f)).x, (c + forward * frontAxleZ - right * (trackWidth * 0.5f)).z);
            float hFR = SampleGround((c + forward * frontAxleZ + right * (trackWidth * 0.5f)).x, (c + forward * frontAxleZ + right * (trackWidth * 0.5f)).z);
            float hRL = SampleGround((c + forward * rearAxleZ - right * (trackWidth * 0.5f)).x, (c + forward * rearAxleZ - right * (trackWidth * 0.5f)).z);
            float hRR = SampleGround((c + forward * rearAxleZ + right * (trackWidth * 0.5f)).x, (c + forward * rearAxleZ + right * (trackWidth * 0.5f)).z);

            float frontAvg = (hFL + hFR) * 0.5f;
            float rearAvg = (hRL + hRR) * 0.5f;
            float leftAvg = (hFL + hRL) * 0.5f;
            float rightAvg = (hFR + hRR) * 0.5f;

            float targetY = (frontAvg + rearAvg) * 0.5f;
            float targetPitch = Mathf.Atan2(rearAvg - frontAvg, frontAxleZ - rearAxleZ) * Mathf.Rad2Deg;
            float targetRoll = Mathf.Atan2(rightAvg - leftAvg, trackWidth) * Mathf.Rad2Deg;

            if (instant)
            {
                groundY = targetY;
                terrainPitch = targetPitch;
                terrainRoll = targetRoll;
                groundYVel = 0f;
            }
            else
            {
                groundY = Mathf.SmoothDamp(groundY, targetY, ref groundYVel, 0.09f);
                float k = 1f - Mathf.Exp(-8f * Time.deltaTime);
                terrainPitch = Mathf.Lerp(terrainPitch, targetPitch, k);
                terrainRoll = Mathf.Lerp(terrainRoll, targetRoll, k);
            }
        }

        private void UpdateSuspension(float dt)
        {
            // Пружина кузова: проезд по зомби и неровностям даёт толчок.
            suspensionVelocity += (-suspensionOffset * 130f - suspensionVelocity * 13f) * dt;
            suspensionOffset += suspensionVelocity * dt;
            suspensionOffset = Mathf.Clamp(suspensionOffset, -0.22f, 0.18f);

            // Лёгкая вибрация на скорости.
            float vibration = Mathf.Sin(Time.time * 17f) * 0.006f * Mathf.Clamp01(Mathf.Abs(speed) / 5f);
            if (body != null)
            {
                body.localPosition = new Vector3(0f, suspensionOffset + vibration, 0f);
                body.localRotation = Quaternion.Euler(leanPitch, 0f, leanRoll);
            }
        }

        private void ApplyRootPose()
        {
            SampleGroundPose(false);
            Vector3 p = transform.position;
            transform.position = new Vector3(p.x, groundY, p.z);
            transform.rotation = Quaternion.Euler(terrainPitch, yaw, terrainRoll);
        }

        private void ApplyWheelPose()
        {
            wheelSpin += (speed / wheelRadius) * Mathf.Rad2Deg * Time.deltaTime;
            wheelSpin = Mathf.Repeat(wheelSpin, 360f);

            if (wheelFL != null) wheelFL.localRotation = Quaternion.Euler(0f, steer, 0f);
            if (wheelFR != null) wheelFR.localRotation = Quaternion.Euler(0f, steer, 0f);
            if (spinFL != null) spinFL.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
            if (spinFR != null) spinFR.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
            if (spinRL != null) spinRL.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
            if (spinRR != null) spinRR.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);

            if (steeringWheel != null)
                steeringWheel.localRotation = steerWheelBase * Quaternion.AngleAxis(-steer * 4.2f, Vector3.up);
        }

        private void UpdateChainsawVisual(float dt)
        {
            if (chainsawVisual == null || !chainsawVisual.gameObject.activeSelf) return;

            // Пила молотит постоянно, пока водитель за рулём (и на месте, и на ходу).
            bool running = DriverSeated && !RvUpgradeUI.IsOpen && !WorkbenchUI.IsOpen && !RouletteUI.IsOpen && !ClothingUI.IsOpen && !WeaponModShopUI.IsOpen;
            if (!running)
            {
                if (chainsawBar != null) chainsawBar.localRotation = Quaternion.identity;
                return;
            }

            chainsawAngle = Mathf.Repeat(chainsawAngle + 1500f * dt, 360f);
            if (chainsawBar != null)
                chainsawBar.localRotation = Quaternion.Euler(Mathf.Sin(chainsawAngle * Mathf.Deg2Rad) * 2.2f, 0f,
                    Mathf.Cos(chainsawAngle * 1.7f * Mathf.Deg2Rad) * 1.4f);
            if (chainsawSprocket != null)
                chainsawSprocket.localRotation = Quaternion.Euler(chainsawAngle, 0f, 0f);
        }

        private void CarryAndSeatPlayer()
        {
            FirstPersonController p = Game.Player;
            if (p == null) return;

            if (seatedSeat != null)
            {
                SnapSeatedPlayer();
                IsPlayerAboard = true;
                return;
            }

            if (!hasPrev)
            {
                UpdateAboardState();
                return;
            }

            UpdateAboardState();
            if (IsPlayerAboard && p.ControlEnabled)
            {
                Matrix4x4 delta = transform.localToWorldMatrix * prevWorldToLocal;
                Vector3 newPos = delta.MultiplyPoint3x4(p.transform.position);
                float dyaw = Mathf.DeltaAngle(prevYaw, yaw);
                p.ApplyPlatformMotion(newPos, dyaw);
            }
        }

        private void UpdateAboardState()
        {
            FirstPersonController p = Game.Player;
            if (p == null)
            {
                IsPlayerAboard = false;
                return;
            }
            if (seatedSeat != null)
            {
                IsPlayerAboard = true;
                return;
            }

            Vector3 local = transform.InverseTransformPoint(p.transform.position);
            IsPlayerAboard = local.y > 0.2f && local.y < 5.45f &&
                             local.x > -2.05f && local.x < 2.05f &&
                             local.z > -5.75f && local.z < 5.75f;
        }

        // =====================================================================
        //  Наезд на зомби и бензопила
        // =====================================================================

        private void HandleRam(float dt)
        {
            float absSpeed = Mathf.Abs(speed);
            bool moving = absSpeed > 0.6f;
            bool hasSaw = Upgrades != null && Upgrades.Has(RvUpgradeKind.Chainsaw);
            // Постоянная рубка перед бампером, пока водитель сидит за рулём.
            bool sawOn = hasSaw && DriverSeated;
            if (!moving && !sawOn) return;

            if (ramCooldown.Count > 160) PruneCooldowns(ramCooldown);
            if (sawCooldown.Count > 160) PruneCooldowns(sawCooldown);

            bool bull = Upgrades != null && Upgrades.Has(RvUpgradeKind.BullBar);
            Vector3 boxCenter = transform.TransformPoint(new Vector3(0f, 1.35f, 0.1f));
            int count = Physics.OverlapBoxNonAlloc(boxCenter, new Vector3(1.9f, 1.5f, 7.5f),
                overlapBuffer, transform.rotation, ~0, QueryTriggerInteraction.Ignore);

            ramSeen.Clear();
            float now = Time.time;
            for (int i = 0; i < count; i++)
            {
                Collider col = overlapBuffer[i];
                if (col == null || col.isTrigger) continue;
                Zombie z = col.GetComponentInParent<Zombie>();
                if (z == null || z.health == null || z.health.IsDead) continue;
                if (!ramSeen.Add(z)) continue;
                if (col.GetComponentInParent<RvController>() == this) continue;

                Vector3 local = transform.InverseTransformPoint(z.transform.position + Vector3.up * 0.8f);
                bool inFront = speed > 0.5f ? local.z > 3.9f : speed < -0.5f ? local.z < -3.9f : false;
                bool under = local.z > -5.25f && local.z < 5.25f && Mathf.Abs(local.x) < 1.95f;
                bool inSaw = sawOn && local.z > 4.5f && local.z < 7.3f && Mathf.Abs(local.x) < 1.45f;

                int id = z.GetInstanceID();
                Vector3 hitPoint = z.transform.position + Vector3.up * 1.0f;
                Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                Vector3 dir = forward * (speed >= 0f ? 1f : -1f);

                if (moving && (inFront || under))
                {
                    float last;
                    if (!ramCooldown.TryGetValue(id, out last) || now - last > 0.45f)
                    {
                        ramCooldown[id] = now;
                        float mult = 1f + (bull ? 0.4f : 0f) + (hasSaw ? 0.6f : 0f);
                        float dmgF = (24f + absSpeed * 12f) * mult * (under && !inFront ? 0.7f : 1f);
                        int dmg = Mathf.Max(5, Mathf.RoundToInt(dmgF));

                        Vector3 knockDir = (dir + Vector3.up * 0.12f).normalized;
                        z.RegisterHit(hitPoint, knockDir, Mathf.Clamp(absSpeed / 5.5f, 0.8f, 2.6f), dmg, false);
                        WeaponController.MarkNonWeaponDamage();
                        z.health.Damage(dmg);
                        Effects.Impact(hitPoint, -knockDir, new Color(0.75f, 0.1f, 0.08f));
                        Effects.BloodSpray(hitPoint, knockDir, 1.15f, 8, true);
                        if (!z.health.IsDead) Effects.DamageNumber(hitPoint + Vector3.up * 0.75f, dmg, false);

                        float keep;
                        if (bull) keep = hasSaw ? 0.96f : 0.9f;
                        else keep = hasSaw ? 0.88f : 0.76f;
                        speed *= keep;
                        suspensionVelocity -= Mathf.Clamp(0.5f + absSpeed * 0.07f, 0.5f, 1.15f);
                    }
                }

                if (inSaw)
                {
                    float lastSaw;
                    if (!sawCooldown.TryGetValue(id, out lastSaw) || now - lastSaw > 0.25f)
                    {
                        sawCooldown[id] = now;
                        int dmg = 22;
                        z.RegisterHit(hitPoint, (forward + Vector3.up * 0.1f).normalized, 1.5f, dmg, false);
                        WeaponController.MarkNonWeaponDamage();
                        z.health.Damage(dmg);
                        Effects.BloodSpray(hitPoint, forward, 1.3f, 10, true);
                        Effects.Impact(hitPoint, -forward, new Color(0.75f, 0.1f, 0.08f));
                        if (!z.health.IsDead) Effects.DamageNumber(hitPoint + Vector3.up * 0.75f, dmg, false);
                    }
                }
            }
        }

        private static void PruneCooldowns(Dictionary<int, float> dict)
        {
            float now = Time.time;
            var stale = new List<int>();
            foreach (var kv in dict)
                if (now - kv.Value > 6f) stale.Add(kv.Key);
            for (int i = 0; i < stale.Count; i++) dict.Remove(stale[i]);
        }

        private void UpdatePrompt()
        {
            if (Game.Hud == null) return;
            if (seatedSeat == null) return;
            if (Game.Player == null || Game.Player.health == null || Game.Player.health.IsDead) return;

            if (seatedSeat.kind == RvSeatKind.Driver)
            {
                string speedText = "   ·   " + Mathf.RoundToInt(Mathf.Abs(speed) * 3.6f) + " км/ч";
                Game.Hud.SetHint("W/S — вперёд/назад · A/D — руль · Пробел — тормоз · E — выйти" + speedText);
            }
            else
            {
                Game.Hud.SetHint("Пассажир · E — выйти из дома на колёсах");
            }
        }
    }
}
