using UnityEngine;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 對應原 Web 專案學生友軍（22 位）與敵軍／Boss（27 種）單位設定。
    /// 數值來自 src/data/gameData.ts，並依 WORLD_TO_3D = 0.03 換算射程與速度。
    /// </summary>
    public class UnitController : MonoBehaviour
    {
        public enum UnitFaction
        {
            Ally,
            Enemy,
            Boss
        }

        [Header("單位身分 (Unit Identity)")]
        [SerializeField] private string unitId = "normal_student";
        [SerializeField] private string unitDisplayName = "普通學生";
        [SerializeField] private string roleLabel = "廉價肉盾";
        [SerializeField] private UnitFaction faction = UnitFaction.Ally;
        [Range(1, 20)]
        [SerializeField] private int unitLevel = 1;
        [Range(0, 2)]
        [SerializeField] private int evolutionTier = 0;

        [Header("戰鬥數值 (Combat Stats)")]
        [SerializeField] private float moveSpeed = 2.88f;
        [SerializeField] private float attackDamage = 34f;
        [SerializeField] private float attackRange = 1.38f;
        [SerializeField] private float attackCooldown = 1.05f;
        [SerializeField] private float maxHealth = 210f;
        [SerializeField] private bool isAreaAttack = false;
        [SerializeField] private int summonCost = 75;

        [Header("路線與組件參照 (Lane & Component Links)")]
        [Range(0, 2)]
        [SerializeField] private int assignedLane = 1;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private SphereCollider detectionRangeTrigger;
        [SerializeField] private HealthSystem healthSystem;
        [SerializeField] private CombatSystem combatSystem;
        [SerializeField] private Animator animator;

        public UnitFaction Faction => faction;
        public string UnitDisplayName => unitDisplayName;
        public float AttackRange => attackRange;
        public float MaxHealth => maxHealth;

        /// <summary>計算單位推進方向（友方 +X 向右攻塔，敵方／Boss -X 向左推進）。</summary>
        public Vector3 GetAdvanceDirection()
        {
            return faction == UnitFaction.Ally ? Vector3.right : Vector3.left;
        }

        /// <summary>展示用攻擊發動流程。</summary>
        public void ExecuteAttack()
        {
            if (animator != null) animator.SetTrigger("Attack");
            if (combatSystem != null)
            {
                combatSystem.PerformAttackCheck(attackPoint, attackRange, attackDamage);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Color gizmoColor = faction switch
            {
                UnitFaction.Ally => new Color(0.22f, 0.74f, 0.97f, 0.85f),
                UnitFaction.Boss => new Color(0.85f, 0.15f, 0.22f, 0.9f),
                _ => new Color(0.88f, 0.35f, 0.30f, 0.85f)
            };
            Gizmos.color = gizmoColor;
            Vector3 origin = attackPoint != null ? attackPoint.position : transform.position;
            Gizmos.DrawWireSphere(origin, attackRange);
        }
    }
}
