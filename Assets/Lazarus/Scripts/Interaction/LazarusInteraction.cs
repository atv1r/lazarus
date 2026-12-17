using System.Collections.Generic;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Всё, что можно использовать по клавише E: двери, верстак, место отдыха.</summary>
    public interface IInteractable
    {
        string Prompt { get; }
        Vector3 InteractPosition { get; }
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

        public string Prompt => open ? "[E] Закрыть дверь" : "[E] Открыть дверь";
        public Vector3 InteractPosition => transform.position;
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

    /// <summary>Верстак в лагере: открывает меню улучшения оружия и изготовления патронов.</summary>
    public class WorkbenchStation : MonoBehaviour, IInteractable
    {
        public string Prompt => "[E] Верстак: улучшить оружие и сделать патроны";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1f;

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

    /// <summary>Место у костра в лагере: перекантоваться — пропустить паузу до волны и подлечиться.</summary>
    public class RestSpot : MonoBehaviour, IInteractable
    {
        public string Prompt => "[E] Перекантоваться у костра (пропустить паузу)";
        public Vector3 InteractPosition => transform.position + Vector3.up * 0.4f;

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
            if (Game.Waves == null) return;

            if (Game.Waves.phase != WaveDirector.Phase.Preparation)
            {
                Game.Message("Не время отдыхать — идёт волна!");
                return;
            }

            if (Game.Waves.timer <= 2f)
            {
                Game.Message("Ночь уже близко — отдых не нужен.");
                return;
            }

            if (Game.Player != null && Game.Player.health != null)
                Game.Player.health.Heal(30f);

            Game.Waves.SkipPreparation();
        }
    }
}
