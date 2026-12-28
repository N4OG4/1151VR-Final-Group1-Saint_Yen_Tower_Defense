using UnityEngine;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 對應原 Web 專案主角 12 種主動技能（裝備 3 格：K / L / U）與下課鐘聲砲。
    /// </summary>
    public class SkillSystem : MonoBehaviour
    {
        [System.Serializable]
        public class SkillSlotData
        {
            public string skillId;
            public string displayName;
            public KeyCode hotkey;
            [Range(1, 10)] public int skillLevel;
            public float cooldownSeconds;
            public float powerMultiplier;
        }

        [Header("裝備技能欄位 (Equipped Hero Skills — 3 / 12)")]
        [SerializeField] private SkillSlotData[] equippedSkills = new SkillSlotData[]
        {
            new SkillSlotData { skillId = "dash",  displayName = "程式衝刺斬", hotkey = KeyCode.K, skillLevel = 3, cooldownSeconds = 4.5f, powerMultiplier = 1.75f },
            new SkillSlotData { skillId = "rally", displayName = "歐趴旗幟",   hotkey = KeyCode.L, skillLevel = 2, cooldownSeconds = 8.0f, powerMultiplier = 1.40f },
            new SkillSlotData { skillId = "nova",  displayName = "除錯衝擊波", hotkey = KeyCode.U, skillLevel = 2, cooldownSeconds = 6.5f, powerMultiplier = 2.10f }
        };

        [Header("下課鐘聲砲 (School Bell Cannon — Key E)")]
        [SerializeField] private float cannonChargeDuration = 24f;
        [Range(0f, 1f)]
        [SerializeField] private float currentCannonCharge = 0.72f;
        [SerializeField] private GameObject skillEffectPrefab;

        /// <summary>檢查指定欄位是否已配置技能。</summary>
        public bool TryCastSlot(int slotIndex)
        {
            if (equippedSkills == null || slotIndex < 0 || slotIndex >= equippedSkills.Length)
                return false;

            SkillSlotData slot = equippedSkills[slotIndex];
            if (skillEffectPrefab != null)
            {
                Instantiate(skillEffectPrefab, transform.position, Quaternion.identity);
            }
            Debug.Log($"[Demo] Cast Skill: {slot.displayName} (Lv.{slot.skillLevel})");
            return true;
        }

        /// <summary>取得下課鐘聲砲是否已滿能量。</summary>
        public bool IsCannonReady()
        {
            return currentCannonCharge >= 1f;
        }
    }
}
