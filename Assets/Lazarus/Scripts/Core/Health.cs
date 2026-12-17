using System;
using UnityEngine;

namespace Lazarus
{
    public class Health : MonoBehaviour
    {
        [Header("Боевые параметры")]
        public float max = 100f;
        public float current = 100f;

        [Header("Регенерация (у зомби = 0)")]
        public float regenDelay = 7f;
        public float regenRate = 6f;

        public event Action<Health, float> OnDamage;
        public event Action<Health> OnDeath;

        private float lastHitTime = -999f;

        public bool IsDead => current <= 0f;
        public float Normalized => max <= 0f ? 0f : Mathf.Clamp01(current / max);

        public void Damage(float amount, Health attacker = null)
        {
            if (IsDead || amount <= 0f) return;

            current = Mathf.Max(0f, current - amount);
            lastHitTime = Time.time;
            OnDamage?.Invoke(this, amount);

            if (current <= 0f) OnDeath?.Invoke(this);
        }

        public void Heal(float amount)
        {
            if (IsDead) return;
            current = Mathf.Min(max, current + amount);
        }

        private void Update()
        {
            if (!IsDead && regenRate > 0f && current < max && Time.time - lastHitTime >= regenDelay)
                current = Mathf.Min(max, current + regenRate * Time.deltaTime);
        }
    }
}
