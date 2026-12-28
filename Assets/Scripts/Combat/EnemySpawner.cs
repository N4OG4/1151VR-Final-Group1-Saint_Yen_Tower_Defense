using UnityEngine;

namespace FurenShengyan.Demo
{
    /// <summary>
    /// [Unity 展示原型腳本] 對應原 Web 專案主線波次出兵與無盡生存循環刷怪系統。
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        public enum SpawnMode
        {
            CampaignWaves,
            EndlessSurvival
        }

        [Header("出兵模式 (Spawner Mode)")]
        [SerializeField] private SpawnMode spawnMode = SpawnMode.CampaignWaves;
        [SerializeField] private float spawnInterval = 4.2f;
        [SerializeField] private int maxActiveEnemies = 18;
        [SerializeField] private bool bossSpawnedOnMiddleLane = true;

        [Header("Prefab 與生成點 (Prefabs & Spawn Points)")]
        [SerializeField] private GameObject enemyUnitPrefab;
        [SerializeField] private GameObject bossPrefab;
        [SerializeField] private Transform[] laneSpawnPoints;
        [SerializeField] private Transform enemyContainer;

        [Header("無盡生存參數 (Endless Scaling)")]
        [SerializeField] private float survivalWaveDuration = 45f;
        [SerializeField] private float difficultyGrowthRate = 1.15f;

        /// <summary>依路線索引取得生成點座標。</summary>
        public Vector3 GetSpawnPosition(int laneIndex)
        {
            if (laneSpawnPoints == null || laneSpawnPoints.Length == 0)
            {
                return transform.position;
            }
            int safeIndex = Mathf.Clamp(laneIndex, 0, laneSpawnPoints.Length - 1);
            return laneSpawnPoints[safeIndex] != null ? laneSpawnPoints[safeIndex].position : transform.position;
        }

        /// <summary>展示用生成敵軍單位方法（需在 Play Mode 搭配 Prefab 呼叫）。</summary>
        public GameObject SpawnEnemyPreview(int laneIndex, bool spawnBoss = false)
        {
            GameObject prefab = spawnBoss ? bossPrefab : enemyUnitPrefab;
            if (prefab == null) return null;
            return Instantiate(prefab, GetSpawnPosition(laneIndex), Quaternion.identity, enemyContainer);
        }
    }
}
