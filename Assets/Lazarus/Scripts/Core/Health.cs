using System;
using UnityEngine;

namespace Lazarus
{
    /// <summary>Тип полученного урона — от него зависит, как экран реагирует (кровь или кислота).</summary>
    public enum DamageKind { Generic, Blood, Acid }

    public class Health : MonoBehaviour
    {
        [Header("Боевые параметры")]
        public float max = 100f;
        public float current = 100f;

        [Header("Регенерация (у зомби = 0)")]
        public float regenDelay = 7f;
        public float regenRate = 6f;

        [Header("Бронежилет (только у игрока)")]
        public float armor = 0f;
        public float maxArmor = 100f;
        /// <summary>Доля урона, которую принимает на себя броня, пока не исчерпана.</summary>
        public float armorAbsorb = 0.65f;

        public event Action<Health, float> OnDamage;
        public event Action<Health> OnDeath;
        public event Action<Health> OnArmorChanged;

        private float lastHitTime = -999f;

        /// <summary>Тип последнего урона и его величина (для HUD: кровь или зелёная слизь).</summary>
        public DamageKind LastDamageKind { get; private set; } = DamageKind.Blood;
        public float LastDamageAmount { get; private set; }

        public bool IsDead => current <= 0f;
        public float Normalized => max <= 0f ? 0f : Mathf.Clamp01(current / max);
        public float ArmorNormalized => maxArmor <= 0f ? 0f : Mathf.Clamp01(armor / maxArmor);

        /// <summary>Надеть/обновить бронежилет: броня не складывается, а выставляется по лучшему из надетых.</summary>
        public void EquipArmor(float value)
        {
            armor = Mathf.Clamp(Mathf.Max(armor, value), 0f, maxArmor);
            OnArmorChanged?.Invoke(this);
        }

        public void Damage(float amount, Health attacker = null)
        {
            Damage(amount, attacker, DamageKind.Blood);
        }

        public void Damage(float amount, Health attacker, DamageKind kind)
        {
            if (IsDead || amount <= 0f) return;

            LastDamageKind = kind;
            LastDamageAmount = amount;

            float remaining = amount;
            if (armor > 0f)
            {
                // Броня гасит большую часть урона, пока не пробита; остаток уходит в здоровье.
                float absorbed = Mathf.Min(armor, amount * Mathf.Clamp01(armorAbsorb));
                armor -= absorbed;
                remaining -= absorbed;
                OnArmorChanged?.Invoke(this);
            }

            current = Mathf.Max(0f, current - remaining);
            lastHitTime = Time.time;
            OnDamage?.Invoke(this, remaining);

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
