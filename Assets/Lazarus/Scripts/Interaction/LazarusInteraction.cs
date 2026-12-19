using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Всё, что можно использовать по клавише E: двери, верстак, место отдыха.</summary>
    public interface IInteractable
    {
        /// <summary>Текст действия для подсказки (без клавиши — она рисуется отдельно).</summary>
        string Prompt { get; }
        Vector3 InteractPosition { get; }
        /// <summary>Максимальная дистанция от груди игрока до точки взаимодействия.</summary>
        float InteractRange { get; }
        void Interact();
    }

    public static class InteractableRegistry
    {
        private static readonly List<IInteractable> All = new List<IInteractable>();

        public static void Register(IInteractable item)
        {
            if (item != null && !All.Contains(item)) All.Add(item);
        }

        public static void Unregister(IInteractable item)
        {
            All.Remove(item);
        }

        /// <summary>Скопировать все живые объекты в буфер (мёртвые ссылки вычищаются).</summary>
        public static void Collect(List<IInteractable> buffer)
        {
            buffer.Clear();
            for (int i = All.Count - 1; i >= 0; i--)
            {
                IInteractable item = All[i];
                if (item == null || (item is Object unity && unity == null))
                {
                    All.RemoveAt(i);
                    continue;
                }
                buffer.Add(item);
            }
        }

        public static IInteractable Nearest(Vector3 position, float maxDistance)
        {
            IInteractable best = null;
            float bestSqr = maxDistance * maxDistance;

            for (int i = All.Count - 1; i >= 0; i--)
            {
                IInteractable item = All[i];
                if (item == null || (item is Object unity && unity == null))
                {
                    All.RemoveAt(i);
                    continue;
                }

                float dist = (item.InteractPosition - position).sqrMagnitude;
                if (dist < bestSqr)
                {
                    bestSqr = dist;
                    best = item;
                }
            }

            return best;
        }
    }

    /// <summary>Двустворчатая или одностворчатая дверь: створки висят на петлях и плавно открываются.</summary>
    public class Door : MonoBehaviour, IInteractable
    {
        private readonly List<Transform> hinges = new List<Transform>();
        private readonly List<float> openAngles = new List<float>();
        private bool open;
        private float progress;

        public string Prompt => open ? "Закрыть дверь" : "Открыть дверь";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1.05f;
        public float InteractRange => 1.1f;
        public bool IsOpen => open;

        public void AddHinge(Transform hinge, float angle)
        {
            if (hinge == null) return;
            hinges.Add(hinge);
            openAngles.Add(angle);
            hinge.localRotation = Quaternion.identity;
        }

        private void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        public void Interact()
        {
            open = !open;
        }

        /// <summary>Сразу задать состояние (например, настежь или приоткрыта с самого старта).</summary>
        public void SetOpenInstant(bool value, float? progressOverride = null)
        {
            open = value;
            progress = progressOverride ?? (value ? 1f : 0f);
            ApplyProgress(progress);
        }

        private void Update()
        {
            if (hinges.Count == 0) return;

            float target = open ? 1f : 0f;
            if (Mathf.Approximately(progress, target)) return;

            progress = Mathf.MoveTowards(progress, target, Time.deltaTime * 3.2f);
            ApplyProgress(progress);
        }

        private void ApplyProgress(float value)
        {
            float smooth = value * value * (3f - 2f * value);
            for (int i = 0; i < hinges.Count; i++)
            {
                if (hinges[i] == null) continue;
                hinges[i].localRotation = Quaternion.Euler(0f, openAngles[i] * smooth, 0f);
            }
        }
    }

    /// <summary>Торговец в ларьке лагеря: открывает HUD с апгрейдом, патронами и покупкой скинов.</summary>
    public class StallTrader : MonoBehaviour, IInteractable
    {
        public string Prompt => "Говорить с торговцем";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1.25f;
        public float InteractRange => 2f;

        private void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        public void Interact()
        {
            Game.Workbench?.Open();
        }
    }

    /// <summary>Ателье-гардероб в лагере: примерка и покупка одежды, просмотр достижений.</summary>
    public class ClothingStation : MonoBehaviour, IInteractable
    {
        public string Prompt => "Гардероб: примерить одежду";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1.1f;
        public float InteractRange => 2.2f;

        private void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        public void Interact()
        {
            if (Game.Clothing != null) Game.Clothing.Open();
            else Game.Message("Гардероб пока закрыт.");
        }
    }

    /// <summary>Мастерская модификаций и бронежилетов в третьем ларьке лагеря.</summary>
    public class ModShopStation : MonoBehaviour, IInteractable
    {
        public string Prompt => "Оружейник: модификации и бронежилеты";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1.15f;
        public float InteractRange => 2.2f;

        private void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        public void Interact()
        {
            if (Game.ModShop != null) Game.ModShop.Open();
            else Game.Message("Мастерская модификаций пока закрыта.");
        }
    }

    /// <summary>Совместимость со старым именем: точка взаимодействия торговца в лагере.</summary>
    public class WorkbenchStation : MonoBehaviour, IInteractable
    {
        public string Prompt => "Говорить с торговцем";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1f;
        public float InteractRange => 2f;

        private void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        public void Interact()
        {
            Game.Workbench?.Open();
        }
    }

    /// <summary>Место у костра в лагере: перекантоваться — подлечиться, пока зомби тебя не видят.</summary>
    public class RestSpot : MonoBehaviour, IInteractable
    {
        private const float RestCooldown = 45f;
        private float nextRest;

        public string Prompt
        {
            get
            {
                float left = nextRest - Time.time;
                if (left > 0f)
                    return "Костёр: передышка через " + Mathf.CeilToInt(left) + " с";
                return "Перекантоваться у костра (лечение)";
            }
        }

        public Vector3 InteractPosition => transform.position + Vector3.up * 0.4f;
        public float InteractRange => 2f;

        private void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        public void Interact()
        {
            if (Time.time < nextRest)
            {
                Game.Message("Ещё не отдышался. Зомби в лагерь не заходят — можно подождать.");
                return;
            }
            if (Game.Player == null || Game.Player.health == null) return;

            nextRest = Time.time + RestCooldown;
            Game.Player.health.Heal(45f);
            Game.Message("Ты перевёл дух у костра. В лагере зомби тебя не видят.");
        }
    }
}
