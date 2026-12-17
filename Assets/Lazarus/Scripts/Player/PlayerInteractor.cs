using UnityEngine;
using UnityEngine.InputSystem;

namespace Lazarus
{
    /// <summary>Один E на всё: подобрать оружие/патроны/металлолом, открыть дверь, верстак или отдохнуть у костра.</summary>
    public class PlayerInteractor : MonoBehaviour
    {
        private const float Reach = 3.7f;

        private void Update()
        {
            if (WorkbenchUI.IsOpen || RouletteUI.IsOpen || RvUpgradeUI.IsOpen) return;
            if (RvController.PlayerSeated) return;
            if (WorkbenchUI.ClosedFrame == Time.frameCount || RvUpgradeUI.ClosedFrame == Time.frameCount) return;
            if (Cursor.lockState != CursorLockMode.Locked) return;
            if (Keyboard.current == null) return;

            Vector3 position = transform.position + Vector3.up * 1.1f;

            IInteractable interactable = InteractableRegistry.Nearest(position, Reach);
            WeaponPickup pickup = WeaponPickup.Nearest(position, Reach);
            ScrapPickup scrap = ScrapPickup.Nearest(position, Reach);

            Camera view = Game.Player != null ? Game.Player.viewCamera : null;
            Vector3 eye = view != null ? view.transform.position : position + Vector3.up * 0.5f;
            Vector3 gaze = view != null ? view.transform.forward : transform.forward;

            float best = float.MaxValue;
            string prompt = null;
            System.Action action = null;
            WeaponPickup focusedPickup = null;

            if (interactable != null)
            {
                float dist = (interactable.InteractPosition - position).sqrMagnitude;
                if (dist < best)
                {
                    best = dist;
                    prompt = interactable.Prompt;
                    action = interactable.Interact;
                }
            }

            if (pickup != null && PickupInSight(pickup.transform.position, eye, gaze))
            {
                float dist = (pickup.transform.position - position).sqrMagnitude;
                if (dist < best)
                {
                    best = dist;
                    prompt = pickup.PromptText;
                    action = pickup.Collect;
                    focusedPickup = pickup;
                }
            }

            if (scrap != null && PickupInSight(scrap.transform.position, eye, gaze))
            {
                float dist = (scrap.transform.position - position).sqrMagnitude;
                if (dist < best)
                {
                    best = dist;
                    prompt = scrap.PromptText;
                    action = scrap.Collect;
                    focusedPickup = null;
                }
            }

            WeaponPickup.SetFocus(focusedPickup);
            if (prompt == null) return;

            Game.Hud?.SetPrompt(prompt);
            if (Keyboard.current.eKey.wasPressedThisFrame) action?.Invoke();
        }

        /// <summary>Подсказка к предмету появляется только вблизи или когда игрок действительно смотрит на него.</summary>
        private static bool PickupInSight(Vector3 point, Vector3 eye, Vector3 gaze)
        {
            Vector3 to = point - eye;
            float dist = to.magnitude;
            if (dist < 2.35f) return true;
            if (dist > 4.2f) return false;
            return Vector3.Dot(to / dist, gaze) > 0.58f;
        }
    }
}
