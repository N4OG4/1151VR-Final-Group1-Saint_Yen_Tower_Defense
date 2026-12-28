using UnityEngine;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 對應原 Web 專案 battleEngine.ts 的主角直控與三路移動系統。
    /// 注意：原專案使用 TypeScript 連續 lanePos 座標，本腳本為 Unity 展示原型對應。
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public enum HeroSkinType
        {
            DefaultCoder, // 資工先鋒
            Suit,         // 西裝造型
            Christmas,    // 聖誕造型
            Jersey,       // 球衣造型
            Gala          // 盛裝造型（非 Boss 5% 魅惑）
        }

        [Header("主角基本屬性 (Hero Stats)")]
        [SerializeField] private string heroDisplayName = "資工先鋒";
        [SerializeField] private HeroSkinType equippedSkin = HeroSkinType.DefaultCoder;
        [SerializeField] private float moveSpeed = 7.2f;
        [SerializeField] private float laneSwitchSpeed = 8.5f;

        [Header("三路戰線設定 (Three-Lane Bounds)")]
        [SerializeField] private float upperLaneZ = 3.85f;
        [SerializeField] private float middleLaneZ = 0f;
        [SerializeField] private float lowerLaneZ = -3.85f;
        [SerializeField] private int currentLaneIndex = 1;

        [Header("普攻與組件參照 (Attack & References)")]
        [SerializeField] private float basicAttackDamage = 95f;
        [SerializeField] private float basicAttackRange = 3.66f;
        [SerializeField] private float basicAttackCooldown = 0.35f;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private HealthSystem healthSystem;
        [SerializeField] private CombatSystem combatSystem;
        [SerializeField] private SkillSystem skillSystem;
        [SerializeField] private Animator animator;

        private float attackCooldownTimer;

        private void Update()
        {
            // 展示原型僅保留最小可讀結構，不在編輯模式下執行完整戰鬥邏輯
            if (attackCooldownTimer > 0f)
            {
                attackCooldownTimer -= Time.deltaTime;
            }
        }

        /// <summary>將主角位置限制在聖言樓三路戰線範圍內。</summary>
        public void ClampToLaneBounds(float minX, float maxX)
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.z = Mathf.Clamp(pos.z, lowerLaneZ, upperLaneZ);
            transform.position = pos;
        }

        /// <summary>依索引切換上、中、下路線（0: 下路, 1: 中路, 2: 上路）。</summary>
        public float GetLaneZ(int laneIndex)
        {
            return laneIndex switch
            {
                0 => lowerLaneZ,
                2 => upperLaneZ,
                _ => middleLaneZ
            };
        }

        /// <summary>觸發主角普攻展示動作。</summary>
        public void TriggerBasicAttack()
        {
            if (attackCooldownTimer > 0f) return;
            attackCooldownTimer = basicAttackCooldown;
            if (animator != null) animator.SetTrigger("Attack");
            if (combatSystem != null) combatSystem.PerformAttackCheck(attackPoint, basicAttackRange, basicAttackDamage);
        }

        private void OnDrawGizmosSelected()
        {
            if (attackPoint == null) return;
            Gizmos.color = new Color(1f, 0.78f, 0.15f, 0.85f);
            Gizmos.DrawWireSphere(attackPoint.position, basicAttackRange);
        }
    }
}
