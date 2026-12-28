using UnityEngine;
using UnityEngine.UI;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 統一管理戰場 HUD、血條、體力顯示與結算介面參照。
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("HUD 文字顯示 (Text Displays)")]
        [SerializeField] private Text stageTitleText;
        [SerializeField] private Text battleTimerText;
        [SerializeField] private Text staminaText;
        [SerializeField] private Text gradeSummaryText;

        [Header("血條與面板 (Bars & Panels)")]
        [SerializeField] private RectTransform playerBaseBarFill;
        [SerializeField] private RectTransform enemyBaseBarFill;
        [SerializeField] private GameObject unitDeploymentPanel;
        [SerializeField] private GameObject skillPanel;
        [SerializeField] private GameObject pauseOverlay;

        [Header("編隊卡片預製物 (UI Prefab)")]
        [SerializeField] private GameObject unitDeploymentCardPrefab;

        /// <summary>更新戰鬥計時文字（MM:SS）。</summary>
        public void UpdateTimerDisplay(float elapsedSeconds)
        {
            if (battleTimerText == null) return;
            int mins = Mathf.FloorToInt(elapsedSeconds / 60f);
            int secs = Mathf.FloorToInt(elapsedSeconds % 60f);
            battleTimerText.text = $"{mins:00}:{secs:00}";
        }

        /// <summary>更新主塔血條水平比例。</summary>
        public void SetBarRatio(RectTransform fillRect, float normalizedRatio)
        {
            if (fillRect == null) return;
            Vector3 scale = fillRect.localScale;
            scale.x = Mathf.Clamp01(normalizedRatio);
            fillRect.localScale = scale;
        }

        /// <summary>切換暫停面板顯示狀態。</summary>
        public void SetPauseVisible(bool visible)
        {
            if (pauseOverlay != null)
            {
                pauseOverlay.SetActive(visible);
            }
        }
    }
}
