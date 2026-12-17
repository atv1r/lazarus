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
            camGo.transform.localPosition = new Vector3(0f, 1.62f, 0f);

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
                viewCamera.transform.localPosition = new Vector3(0f, 1.62f, 0f);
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
                    Game.Hud?.DamageFlash();
                    Game.Message("−" + Mathf.RoundToInt(amount) + " HP");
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
            if (WorkbenchUI.IsOpen || RouletteUI.IsOpen || RvUpgradeUI.IsOpen || RvController.PlayerSeated) return;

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

            if (viewCamera != null)
            {
                viewCamera.transform.localPosition = new Vector3(0f, 1.62f + bob, 0f);
                viewCamera.transform.localRotation = Quaternion.Euler(pitch - recoil, 0f, 0f);
            }
        }
    }
}
