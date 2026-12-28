using System;
using UnityEngine;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 負責血量、受傷、擊退門檻與死亡事件展示。
    /// 對應原 Web 專案 battleEngine.ts 的 hp / maxHp / kbCount 與復活判定概念。
    /// </summary>
    public class HealthSystem : MonoBehaviour
    {
        [Header("血量設定 (Health Configuration)")]
        [SerializeField] private float maxHealth = 210f;
        [SerializeField] private float currentHealth = 210f;
        [Range(0f, 0.9f)]
        [SerializeField] private float damageReductionRatio = 0f;

        [Header("擊退與防禦狀態 (Knockback & Shield)")]
        [SerializeField] private int knockbackSegments = 2;
        [SerializeField] private bool hasAntiBackdoorBarrier = false;
        [SerializeField] private bool isDead = false;

        [Header("UI 顯示參照 (Health Bar Link)")]
        [SerializeField] private RectTransform healthFillRect;
        [SerializeField] private Animator animator;

        public event Action<float, float> OnHealthChanged;
        public event Action OnUnitDied;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead => isDead;

        /// <summary>套用傷害並更新血條比例與死亡狀態。</summary>
        public float ApplyDamage(float rawDamage)
        {
            if (isDead || hasAntiBackdoorBarrier) return 0f;

            float finalDamage = Mathf.Max(1f, rawDamage * (1f - damageReductionRatio));
            currentHealth = Mathf.Max(0f, currentHealth - finalDamage);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (healthFillRect != null && maxHealth > 0f)
            {
                Vector3 scale = healthFillRect.localScale;
                scale.x = Mathf.Clamp01(currentHealth / maxHealth);
                healthFillRect.localScale = scale;
            }

            if (currentHealth <= 0f)
            {
                HandleDeath();
            }
            else if (animator != null)
            {
                animator.SetTrigger("Hit");
            }

            return finalDamage;
        }

        /// <summary>恢復指定血量。</summary>
        public void Heal(float amount)
        {
            if (isDead) return;
            currentHealth = Mathf.Min(maxHealth, currentHealth + Mathf.Max(0f, amount));
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        /// <summary>重置血量至滿值（展示重置用）。</summary>
        public void ResetHealth()
        {
            isDead = false;
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private void HandleDeath()
        {
            isDead = true;
            if (animator != null) animator.SetTrigger("Die");
            OnUnitDied?.Invoke();
        }
    }
}
