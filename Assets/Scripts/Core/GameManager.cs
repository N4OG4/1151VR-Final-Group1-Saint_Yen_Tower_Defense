using UnityEngine;
using UnityEngine.SceneManagement;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 對應原 Web 專案 src/App.tsx 的 9 狀態機。
    /// 注意：本檔案為 Unity Editor 技術展示對應結構，並非原始 React/Three.js 執行碼。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public enum GameFlowState
        {
            Admission,
            CharacterCreation,
            MainMenu,
            Battlefield,
            GachaAndFormation,
            EndlessMode,
            Results,
            Paused
        }

        [Header("遊戲流程狀態 (Game Flow State)")]
        [Tooltip("對應原專案 GameScreenState 的 9 種畫面狀態")]
        [SerializeField] private GameFlowState currentState = GameFlowState.Battlefield;
        [SerializeField] private string playerName = "CSIE-1140888";
        [SerializeField] private string selectedHeroSkin = "default";
        [SerializeField] private int currentStageIndex = 5;

        [Header("資源與經濟 (Currency & Progression)")]
        [Tooltip("對應原專案 xp 經驗值與抽卡貨幣（單抽 150 / 十連抽 1350）")]
        [SerializeField] private int experiencePoints = 1350;
        [SerializeField] private int clearedStagesCount = 5;
        [SerializeField] private int activeDeckSize = 10;

        [Header("場內系統參照 (System References)")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private EnemySpawner enemySpawner;

        public GameFlowState CurrentState => currentState;
        public string PlayerName => playerName;
        public int ExperiencePoints => experiencePoints;

        /// <summary>切換展示狀態與目標場景（展示用介面）。</summary>
        public void ChangeState(GameFlowState nextState, string sceneName = "")
        {
            currentState = nextState;
            if (!string.IsNullOrEmpty(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
        }

        /// <summary>暫停／恢復目前展示狀態。</summary>
        public void TogglePause()
        {
            currentState = currentState == GameFlowState.Paused
                ? GameFlowState.Battlefield
                : GameFlowState.Paused;
            Time.timeScale = currentState == GameFlowState.Paused ? 0f : 1f;
        }

        /// <summary>取得目前章節編號（1–3：計算機概論 / 程式設計 / 資料結構）。</summary>
        public int GetCurrentChapter()
        {
            return Mathf.Clamp(((currentStageIndex - 1) / 5) + 1, 1, 3);
        }
    }
}
