using UnityEngine;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 對應原 Web 專案 resolveMeleeHit / updateProjectiles 與防偷塔結界規則。
    /// 注意：原專案採數學距離與同路門檻 (0.65) 判定；本腳本展示 Unity Physics/OverlapSphere 對應架構。
    /// </summary>
    public class CombatSystem : MonoBehaviour
    {
        [Header("攻擊判定參數 (Detection & Hit Rules)")]
        [Tooltip("對應原專案 SAME_LANE_THRESHOLD = 0.65")]
        [SerializeField] private float sameLaneThreshold = 0.65f;
        [SerializeField] private float aoeRadius = 1.8f;
        [SerializeField] private float hitstopDuration = 0.045f;
        [SerializeField] private LayerMask targetLayerMask;

        [Header("敵塔防禦結界規則 (Anti-Backdoor Barrier)")]
        [Tooltip("無友軍抵達敵塔 360 邏輯單位 (10.8m) 內時，主角對塔傷害為 0；有友軍時為 20%")]
        [SerializeField] private float siegeCheckDistance = 10.8f;
        [Range(0f, 1f)]
        [SerializeField] private float heroTowerDamageMultiplier = 0.2f;

        [Header("投射物與特效預製物 (Prefabs)")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private GameObject skillEffectPrefab;

        /// <summary>以 OverlapSphere 展示 Unity 端攻擊判定概念。</summary>
        public int PerformAttackCheck(Transform origin, float range, float damage)
        {
            if (origin == null) return 0;

            Collider[] hits = Physics.OverlapSphere(origin.position, range, targetLayerMask);
            int appliedCount = 0;

            foreach (Collider col in hits)
            {
                HealthSystem targetHealth = col.GetComponentInParent<HealthSystem>();
                if (targetHealth != null && !targetHealth.IsDead)
                {
                    targetHealth.ApplyDamage(damage);
                    appliedCount++;
                }
            }

            return appliedCount;
        }

        /// <summary>計算主角攻擊敵塔時的結界修正傷害。</summary>
        public float CalculateHeroTowerDamage(float rawDamage, bool hasAlliedSiegeTroops)
        {
            return hasAlliedSiegeTroops ? rawDamage * heroTowerDamageMultiplier : 0f;
        }

        /// <summary>檢查兩物件是否符合三路同路門檻。</summary>
        public bool IsSameLane(float laneAZ, float laneBZ)
        {
            return Mathf.Abs(laneAZ - laneBZ) <= sameLaneThreshold;
        }
    }
}
