using UnityEngine;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 對應原 Web 專案 src/data/gameData.ts（3 章 × 5 關 = 15 關）與成績單換算。
    /// 注意：本檔案為 Unity Editor 展示結構，非原始 React/Three.js 執行碼。
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public enum ChapterSubject
        {
            IntroToComputerScience, // 第 1 章 (1-5F, Boss: 廖教授)
            Programming,            // 第 2 章 (6-10F, Boss: 葉教授)
            DataStructures          // 第 3 章 (11-15F, Final Boss: 張教授)
        }

        [Header("章節與關卡設定 (Campaign Settings)")]
        [SerializeField] private ChapterSubject activeChapter = ChapterSubject.IntroToComputerScience;
        [Range(1, 15)]
        [SerializeField] private int stageNumber = 5;
        [SerializeField] private string stageDisplayName = "5F 計算機概論期中Boss戰 — 廖教授";
        [SerializeField] private bool isBossStage = true;

        [Header("主塔數值 (Base HP — 對應原專案 1F–15F)")]
        [SerializeField] private float playerBaseMaxHealth = 3800f;
        [SerializeField] private float enemyBaseMaxHealth = 8500f;
        [SerializeField] private int stageRewardXp = 1000;

        [Header("學科成績單參數 (Transcript Formula)")]
        [Tooltip("單大層 5 關全通保底 60 分；170s 內滿分 100 分，520s 保底 60 分")]
        [SerializeField] private float fullClearBaseScore = 60f;
        [SerializeField] private float perfectClearSeconds = 170f;
        [SerializeField] private float minimumBonusSeconds = 520f;
        [SerializeField] private float scholarshipThreshold = 90f;

        /// <summary>依通關關數與秒數計算單科學科分數。</summary>
        public int CalculateSubjectGrade(int clearedInChapter, float totalSeconds)
        {
            if (clearedInChapter < 5)
            {
                return Mathf.RoundToInt((clearedInChapter / 5f) * 58f);
            }

            float t = Mathf.InverseLerp(minimumBonusSeconds, perfectClearSeconds, totalSeconds);
            return Mathf.RoundToInt(Mathf.Lerp(fullClearBaseScore, 100f, t));
        }

        /// <summary>判斷三科平均是否達書卷獎門檻（≥ 90 分）。</summary>
        public bool IsScholarshipEligible(int csGrade, int progGrade, int dsGrade)
        {
            float average = (csGrade + progGrade + dsGrade) / 3f;
            return average >= scholarshipThreshold;
        }

        public string GetStageSummary()
        {
            return $"[{activeChapter}] {stageDisplayName} (Reward: {stageRewardXp} XP)";
        }
    }
}
