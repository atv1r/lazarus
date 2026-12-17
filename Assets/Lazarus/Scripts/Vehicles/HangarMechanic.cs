using UnityEngine;

namespace Lazarus
{
    /// <summary>Механик в ангаре у дороги: открывает HUD улучшений дома на колёсах.</summary>
    public class HangarMechanic : MonoBehaviour, IInteractable
    {
        public string Prompt => "Улучшить дом на колёсах";
        public Vector3 InteractPosition => transform.position + Vector3.up * 1.25f;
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
            Game.RvUi?.Open();
        }
    }
}
