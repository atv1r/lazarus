using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lazarus
{
    /// <summary>
    /// Взаимодействие по E: цель выбирается по близости и направлению взгляда.
    /// Подсказка (чёрный квадрат с белой E и названием действия) появляется только когда
    /// игрок подошёл вплотную и смотрит на объект, а не за несколько метров.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        /// <summary>Максимальная дистанция для подбираемых предметов (оружие, патроны, металлолом).</summary>
        private const float PickupReach = 2f;
        /// <summary>Если игрок вплотную (меньше этой доли от радиуса), смотреть на цель не обязательно.</summary>
        private const float CloseFactor = 0.55f;
        /// <summary>Косинус угла обзора: ~0.55 — это конус около 57° от центра экрана.</summary>
        private const float LookDot = 0.55f;
        /// <summary>Допуск у самой цели: собственные коллайдеры объекта (дверь, сиденье, корпус) не считаются преградой.</summary>
        private const float SightSlack = 0.45f;

        private readonly List<IInteractable> interactables = new List<IInteractable>();
        private readonly RaycastHit[] raycastHits = new RaycastHit[16];

        private void Update()
        {
            if (WorkbenchUI.IsOpen || RouletteUI.IsOpen || RvUpgradeUI.IsOpen || ClothingUI.IsOpen || WeaponModShopUI.IsOpen)
            {
                Game.Hud?.ClearPrompt();
                WeaponPickup.SetFocus(null);
                return;
            }
            if (RvController.PlayerSeated) return;
            if (WorkbenchUI.ClosedFrame == Time.frameCount || RvUpgradeUI.ClosedFrame == Time.frameCount ||
                ClothingUI.ClosedFrame == Time.frameCount || WeaponModShopUI.ClosedFrame == Time.frameCount) return;
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                Game.Hud?.ClearPrompt();
                return;
            }
            if (Keyboard.current == null) return;

            Camera view = Game.Player != null ? Game.Player.viewCamera : null;
            Vector3 eye = view != null ? view.transform.position : transform.position + transform.forward * FirstPersonController.EyeForward + Vector3.up * FirstPersonController.EyeHeight;
            Vector3 gaze = view != null ? view.transform.forward : transform.forward;
            Vector3 chest = transform.position + Vector3.up * 1.1f;

            float bestScore = float.MaxValue;
            string prompt = null;
            System.Action action = null;
            WeaponPickup focusedPickup = null;

            // 1. Зарегистрированные объекты: двери, сиденья, торговец, костёр, кейс, механик.
            InteractableRegistry.Collect(interactables);
            for (int i = 0; i < interactables.Count; i++)
            {
                IInteractable item = interactables[i];
                MonoBehaviour mb = item as MonoBehaviour;
                if (mb == null) continue;

                Vector3 anchor = item.InteractPosition;
                float range = Mathf.Max(0.4f, item.InteractRange);
                float dist = Vector3.Distance(chest, anchor);
                if (dist > range) continue;
                if (!TryScore(eye, gaze, anchor, dist, range, mb.transform, out float score)) continue;
                if (score >= bestScore) continue;

                bestScore = score;
                prompt = item.Prompt;
                action = item.Interact;
                focusedPickup = null;
            }

            // 2. Оружие и патроны.
            WeaponPickup pickup = WeaponPickup.Nearest(chest, PickupReach);
            if (pickup != null)
            {
                Vector3 anchor = pickup.transform.position;
                float dist = Vector3.Distance(chest, anchor);
                if (TryScore(eye, gaze, anchor, dist, PickupReach, pickup.transform, out float score) && score < bestScore)
                {
                    bestScore = score;
                    prompt = pickup.PromptText;
                    action = pickup.Collect;
                    focusedPickup = pickup;
                }
            }

            // 3. Металлолом.
            ScrapPickup scrap = ScrapPickup.Nearest(chest, PickupReach);
            if (scrap != null)
            {
                Vector3 anchor = scrap.transform.position + Vector3.up * 0.1f;
                float dist = Vector3.Distance(chest, anchor);
                if (TryScore(eye, gaze, anchor, dist, PickupReach, scrap.transform, out float score) && score < bestScore)
                {
                    bestScore = score;
                    prompt = scrap.PromptText;
                    action = scrap.Collect;
                    focusedPickup = null;
                }
            }

            WeaponPickup.SetFocus(focusedPickup);
            if (string.IsNullOrEmpty(prompt))
            {
                Game.Hud?.ClearPrompt();
                return;
            }

            Game.Hud?.SetPrompt(prompt);
            if (Keyboard.current.eKey.wasPressedThisFrame) action?.Invoke();
        }

        /// <summary>Проверить дистанцию, взгляд и перекрытие; вернуть оценку «чем ближе и центрее, тем лучше».</summary>
        private bool TryScore(Vector3 eye, Vector3 gaze, Vector3 anchor, float dist, float range,
            Transform target, out float score)
        {
            score = float.MaxValue;

            Vector3 to = anchor - eye;
            float eyeDist = to.magnitude;
            float dot = eyeDist > 0.01f ? Vector3.Dot(to / eyeDist, gaze) : 1f;

            bool close = dist <= range * CloseFactor;
            if (!close && dot < LookDot) return false;
            if (Blocked(eye, anchor, target)) return false;

            score = eyeDist - dot * 0.9f + Mathf.Max(0f, dist - range * 0.7f) * 0.6f;
            return true;
        }

        /// <summary>Есть ли между глазами и целью стена/мебель (коллайдеры самой цели игнорируются).</summary>
        private bool Blocked(Vector3 eye, Vector3 anchor, Transform target)
        {
            Vector3 to = anchor - eye;
            float dist = to.magnitude;
            if (dist < 0.25f) return false;

            // Сиденья RV находятся внутри корпуса: для игрока, стоящего в салоне, коллайдеры
            // собственного дома на колёсах не должны считаться преградой (иначе подиум сиденья
            // перекрывает якорь и подсказка «Сесть» не появляется). Снаружи корпус по-прежнему перекрывает.
            RvSeat seat = target != null ? target.GetComponentInParent<RvSeat>() : null;
            RvController rv = seat != null ? seat.rv : null;
            string seatPrefix = target != null ? target.name.Replace("Anchor", "") : null;
            bool insideRv = false;
            if (rv != null)
            {
                Vector3 local = rv.transform.InverseTransformPoint(transform.position);
                insideRv = local.y > 0.4f && local.y < 4.05f &&
                           Mathf.Abs(local.x) < 1.58f && local.z > -5.0f && local.z < 4.95f;
            }

            int count = Physics.RaycastNonAlloc(eye, to / dist, raycastHits, dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = raycastHits[i];
                Collider col = hit.collider;
                if (col == null) continue;
                if (target != null && col.transform.IsChildOf(target)) continue;
                // Из салона детали самого сиденья (подиум, основание) не преграда; перегородка и стены — преграда.
                if (insideRv && rv != null && seatPrefix != null && col.GetComponentInParent<RvController>() == rv &&
                    col.name.StartsWith(seatPrefix)) continue;
                if (col.GetComponentInParent<FirstPersonController>() != null) continue;
                if (hit.distance < dist - SightSlack) return true;
            }
            return false;
        }
    }
}
