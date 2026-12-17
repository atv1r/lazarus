using UnityEngine;

namespace Lazarus
{
    public enum RvSeatKind { Driver, Passenger }

    /// <summary>
    /// Сиденье дома на колёсах: водительское или пассажирское.
    /// E — сесть (через общую систему IInteractable), E сидя — выйти.
    /// </summary>
    public class RvSeat : MonoBehaviour, IInteractable
    {
        public RvController rv;
        public RvSeatKind kind = RvSeatKind.Passenger;

        /// <summary>Смещение глаз от точки сиденья (точка сиденья стоит на полу кабины).</summary>
        public Vector3 eyeOffset = new Vector3(0f, 1.97f, -0.08f);

        /// <summary>Точка выхода из транспорта в локальных координатах корпуса RV.</summary>
        public Vector3 exitLocal = new Vector3(3.05f, 0f, 3.42f);

        public bool Occupied { get; set; }

        public string Prompt
        {
            get
            {
                if (Occupied) return string.Empty;
                return kind == RvSeatKind.Driver
                    ? "[E] Сесть за руль дома на колёсах"
                    : "[E] Сесть на пассажирское сиденье";
            }
        }

        public Vector3 InteractPosition => transform.position + Vector3.up * 0.55f;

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
            if (rv != null) rv.TrySeat(this);
        }
    }
}
