using UnityEngine;

namespace Lazarus
{
    /// <summary>Механик в ангаре у дороги: открывает HUD улучшений дома на колёсах.</summary>
    public class HangarMechanic : MonoBehaviour, IInteractable
    {
        public string Prompt => "[E] Механик: улучшить дом на колёсах";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1.25f;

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
            Game.RvUi?.Open();
        }
    }
}
