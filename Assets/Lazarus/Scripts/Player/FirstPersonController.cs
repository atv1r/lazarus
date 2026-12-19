using UnityEngine;
using UnityEngine.InputSystem;

namespace Lazarus
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        public Camera viewCamera;
        public Health health;
        public float bound = 360f;

        /// <summary>Высота глаз над корнем персонажа: камера выше плеч, чтобы тело не мешало обзору.</summary>
        public const float EyeHeight = 1.78f;
        /// <summary>Вынос камеры вперёд от центра тела: при взгляде вниз тело остаётся видимым.</summary>
        public const float EyeForward = 0.12f;
        public static Vector3 EyeLocalOffset => new Vector3(0f, EyeHeight, EyeForward);

        public float walkSpeed = 5.4f;
        public float sprintSpeed = 9f;
        public float jumpHeight = 1.25f;
        public float gravity = 22f;
        public float mouseSensitivity = 0.09f;
        [HideInInspector] public float aimSensitivity = 1f;
        [HideInInspector] public float startYaw;

        private CharacterController controller;
        private float yaw;
        private float pitch;
        private float verticalVelocity;
        private float recoil;
        private float bobTime;
        private bool controlEnabled = true;

        // Кинематографичная камера (3D-рулетка кейса): плавно уводит камеру от игрока и возвращает обратно.
        private bool cinemaHold;
        private float cinemaBlend;
        private float cinemaBlendSpeed = 2f;
        private Vector3 cinemaPos;
        private Quaternion cinemaRot = Quaternion.identity;
        private float cinemaFov = 75f;
        private Vector3 cinemaFromPos;
        private Quaternion cinemaFromRot = Quaternion.identity;
        private float cinemaFromFov = 75f;
        private const float PlayerFov = 75f;

        /// <summary>Камера сейчас управляется кинематографичным планом (включая плавный переход).</summary>
        public bool CinematicActive => cinemaHold || cinemaBlend > 0.001f;

        /// <summary>Свободное управление персонажем (не отключено посадкой в транспорт).</summary>
        public bool ControlEnabled => controlEnabled;

        public static FirstPersonController Create(Vector3 position, float worldBound, float startYaw = 0f)
        {
            var go = new GameObject("Player");
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(0f, startYaw, 0f);

            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.45f;
            cc.slopeLimit = 50f;

            var fps = go.AddComponent<FirstPersonController>();
            fps.bound = worldBound;
            fps.startYaw = startYaw;
            fps.yaw = startYaw;

            var camGo = new GameObject("PlayerCamera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(go.transform, false);
            camGo.transform.localPosition = EyeLocalOffset;

            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 75f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 700f;
            camGo.AddComponent<AudioListener>();
            fps.viewCamera = cam;

            var weapons = go.AddComponent<WeaponController>();
            weapons.cameraTransform = camGo.transform;
            weapons.player = fps;
            go.AddComponent<PlayerInteractor>();

            var hp = go.AddComponent<Health>();
            hp.max = 100f;
            hp.current = 100f;
            hp.regenDelay = 7f;
            hp.regenRate = 6f;
            fps.health = hp;

            // Видимая модель героя (одежда из гардероба). В первом лице голова скрыта.
            PlayerRig.CreateForPlayer(fps, Game.World);

            return fps;
        }

        /// <summary>Мгновенно переместить игрока (отладочные точки обзора, респавн).</summary>
        public void Teleport(Vector3 position, float yawDeg, float pitchDeg = 0f)
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            bool wasEnabled = controller != null && controller.enabled;
            if (wasEnabled) controller.enabled = false;
            transform.position = position;
            yaw = yawDeg;
            pitch = Mathf.Clamp(pitchDeg, -85f, 85f);
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            verticalVelocity = 0f;
            if (wasEnabled) controller.enabled = true;
            if (viewCamera != null)
            {
                viewCamera.transform.localPosition = new Vector3(0f, EyeHeight, EyeForward);
                viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }

        /// <summary>Включить/выключить управление (например, при посадке в дом на колёсах).</summary>
        public void SetControlEnabled(bool value)
        {
            controlEnabled = value;
            if (controller == null) controller = GetComponent<CharacterController>();
            if (controller != null) controller.enabled = value;
            if (!value)
            {
                verticalVelocity = 0f;
                recoil = 0f;
            }
        }

        /// <summary>Начать кинематографичный план: плавно перевести камеру в мировую точку и удерживать её.</summary>
        public void BeginCinematic(Vector3 worldPos, Quaternion worldRot, float fov, float blendSeconds)
        {
            if (viewCamera == null) return;
            if (!cinemaHold)
            {
                cinemaFromPos = viewCamera.transform.position;
                cinemaFromRot = viewCamera.transform.rotation;
                cinemaFromFov = viewCamera.fieldOfView;
            }
            cinemaPos = worldPos;
            cinemaRot = worldRot;
            cinemaFov = fov;
            cinemaHold = true;
            cinemaBlendSpeed = 1f / Mathf.Max(0.05f, blendSeconds);
        }

        /// <summary>Обновить целевую точку плана (например, кейс переехал после джокера).</summary>
        public void UpdateCinematic(Vector3 worldPos, Quaternion worldRot, float fov)
        {
            cinemaPos = worldPos;
            cinemaRot = worldRot;
            cinemaFov = fov;
        }

        /// <summary>Резко перевести план на новую точку с коротким сглаживанием (телепорт кейса).</summary>
        public void RetargetCinematic(Vector3 worldPos, Quaternion worldRot, float fov, float blendSeconds)
        {
            if (viewCamera == null) return;
            cinemaFromPos = viewCamera.transform.position;
            cinemaFromRot = viewCamera.transform.rotation;
            cinemaFromFov = viewCamera.fieldOfView;
            cinemaPos = worldPos;
            cinemaRot = worldRot;
            cinemaFov = fov;
            cinemaHold = true;
            cinemaBlend = 0f;
            cinemaBlendSpeed = 1f / Mathf.Max(0.05f, blendSeconds);
        }

        /// <summary>Завершить план и плавно вернуть камеру игроку.</summary>
        public void EndCinematic(float blendSeconds)
        {
            if (!cinemaHold) return;
            if (viewCamera != null)
            {
                cinemaFromPos = viewCamera.transform.position;
                cinemaFromRot = viewCamera.transform.rotation;
                cinemaFromFov = viewCamera.fieldOfView;
            }
            cinemaHold = false;
            cinemaBlendSpeed = 1f / Mathf.Max(0.02f, blendSeconds);
        }

        /// <summary>Мгновенно вернуть камеру игроку (отключение кейса, телепорт).</summary>
        public void ResetCinematic()
        {
            cinemaHold = false;
            cinemaBlend = 0f;
            if (viewCamera != null)
            {
                viewCamera.transform.localPosition = EyeLocalOffset;
                viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                viewCamera.fieldOfView = PlayerFov;
            }
        }

        private void LateUpdate()
        {
            if (viewCamera == null) return;

            if (cinemaHold) cinemaBlend = Mathf.MoveTowards(cinemaBlend, 1f, Time.unscaledDeltaTime * cinemaBlendSpeed);
            else if (cinemaBlend > 0f) cinemaBlend = Mathf.MoveTowards(cinemaBlend, 0f, Time.unscaledDeltaTime * cinemaBlendSpeed);
            else return;

            float k = Mathf.SmoothStep(0f, 1f, cinemaBlend);
            Vector3 playerPos = transform.TransformPoint(EyeLocalOffset);
            Quaternion playerRot = transform.rotation * Quaternion.Euler(pitch, 0f, 0f);

            Vector3 pos;
            Quaternion rot;
            float fov;
            if (cinemaHold)
            {
                pos = Vector3.Lerp(cinemaFromPos, cinemaPos, k);
                rot = Quaternion.Slerp(cinemaFromRot, cinemaRot, k);
                fov = Mathf.Lerp(cinemaFromFov, cinemaFov, k);
            }
            else
            {
                float w = 1f - k;
                pos = Vector3.Lerp(cinemaFromPos, playerPos, w);
                rot = Quaternion.Slerp(cinemaFromRot, playerRot, w);
                fov = Mathf.Lerp(cinemaFromFov, PlayerFov, w);
            }

            viewCamera.transform.SetPositionAndRotation(pos, rot);
            viewCamera.fieldOfView = fov;

            if (!cinemaHold && cinemaBlend <= 0.001f)
            {
                viewCamera.transform.localPosition = EyeLocalOffset;
                viewCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                viewCamera.fieldOfView = PlayerFov;
            }
        }

        /// <summary>Перенести пешего игрока вместе с движущейся платформой (пол/крыша дома на колёсах).</summary>
        public void ApplyPlatformMotion(Vector3 newPosition, float deltaYaw)
        {
            if (controller == null || !controller.enabled) return;
            transform.position = newPosition;
            yaw += deltaYaw;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void Start()
        {
            if (health == null) health = GetComponent<Health>();
            if (controller == null) controller = GetComponent<CharacterController>();

            if (health != null)
            {
                health.OnDamage += (h, amount) =>
                {
                    DamageKind kind = h != null ? h.LastDamageKind : DamageKind.Blood;
                    Game.Hud?.DamageFlash(kind);
                    Game.Message((kind == DamageKind.Acid ? "Кислота: −" : "−") + Mathf.RoundToInt(amount) + " HP");
                };
                health.OnDeath += h => Game.Hud?.Message("ТЫ МЁРТВ. Перезапусти сцену: Ctrl+P (стоп → старт).");
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void AddRecoil(float amount)
        {
            recoil = Mathf.Min(6f, recoil + amount);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null || controller == null) return;
            if (!controlEnabled) return;
            if (WorkbenchUI.IsOpen || RouletteUI.IsOpen || RvUpgradeUI.IsOpen || ClothingUI.IsOpen || WeaponModShopUI.IsOpen || RvController.PlayerSeated) return;

            if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = mouse.delta.ReadValue();
                float sensitivity = mouseSensitivity * Mathf.Max(0.05f, aimSensitivity);
                yaw += delta.x * sensitivity;
                pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -85f, 85f);
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }

            float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float z = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            Vector3 input = new Vector3(x, 0f, z);
            if (input.sqrMagnitude > 1f) input.Normalize();

            bool sprint = keyboard.leftShiftKey.isPressed && z > 0f;
            float speed = sprint ? sprintSpeed : walkSpeed;

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (keyboard.spaceKey.wasPressedThisFrame && controller.isGrounded)
                verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
            verticalVelocity -= gravity * Time.deltaTime;

            controller.Move((transform.TransformDirection(input) * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, -bound, bound);
            p.z = Mathf.Clamp(p.z, -bound, bound);
            transform.position = p;

            bobTime += Time.deltaTime * (sprint ? 13f : 9f) * (input.sqrMagnitude > 0.01f ? 1f : 0f);
            float bob = Mathf.Sin(bobTime) * 0.018f * (input.sqrMagnitude > 0.01f ? 1f : 0f);
            recoil = Mathf.Lerp(recoil, 0f, Time.deltaTime * 9f);

            if (viewCamera != null && !CinematicActive)
            {
                viewCamera.transform.localPosition = new Vector3(0f, EyeHeight + bob, EyeForward);
                viewCamera.transform.localRotation = Quaternion.Euler(pitch - recoil, 0f, 0f);
            }
        }
    }
}
