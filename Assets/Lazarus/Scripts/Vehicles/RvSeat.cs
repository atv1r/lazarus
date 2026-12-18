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

        /// <summary>Точка выхода из транспорта в локальных координатах корпуса RV (рядом с сиденьем внутри салона).</summary>
        public Vector3 exitLocal = new Vector3(0.72f, 0.81f, 2.72f);

        /// <summary>Поворот камеры при выходе относительно корпуса RV (180 — лицом к салону и перегородке).</summary>
        public float exitYawOffset = 180f;

        public bool Occupied { get; set; }

        public string Prompt
        {
            get
            {
                if (Occupied) return string.Empty;
                return kind == RvSeatKind.Driver
                    ? "Сесть за руль"
                    : "Сесть на пассажирское сиденье";
            }
        }

        /// <summary>Точка взаимодействия — подушка/спинка сиденья, а не основание подиума.</summary>
        public Vector3 InteractPosition => transform.position + Vector3.up * 1.28f - transform.forward * 0.06f;
        public float InteractRange => 2.0f;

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
