#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FurenShengyan.Demo.Editor
{
    /// <summary>
    /// [Unity Editor 輔助工具] 方便在報告截圖前快速切換場景與檢查 Missing Script。
    /// </summary>
    public static class PresentationValidator
    {
        [MenuItem("Tools/Furen Presentation/Validate Current Scene")]
        public static void ValidateCurrentScene()
        {
            int missingCount = 0;
            GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (GameObject go in allObjects)
            {
                missingCount += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
            }

            if (missingCount == 0)
            {
                EditorUtility.DisplayDialog(
                    "Furen Presentation Validator",
                    $"驗證通過！目前場景共檢查 {allObjects.Length} 個物件，無 Missing Script。",
                    "確定"
                );
            }
            else
            {
                EditorUtility.DisplayDialog(
                    "Furen Presentation Validator",
                    $"偵測到 {missingCount} 個 Missing Script，請檢查 Console。",
                    "確定"
                );
            }
        }

        [MenuItem("Tools/Furen Presentation/Open Battlefield Scene")]
        public static void OpenBattlefield() => EditorSceneManager.OpenScene("Assets/Scenes/Battlefield.unity");

        [MenuItem("Tools/Furen Presentation/Open Prefab Showcase")]
        public static void OpenPrefabShowcase() => EditorSceneManager.OpenScene("Assets/Scenes/PrefabShowcase.unity");

        [MenuItem("Tools/Furen Presentation/Open Admission Scene")]
        public static void OpenAdmission() => EditorSceneManager.OpenScene("Assets/Scenes/Admission.unity");

        [MenuItem("Tools/Furen Presentation/Open Main Menu")]
        public static void OpenMainMenu() => EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");

        [MenuItem("Tools/Furen Presentation/Open Results Scene")]
        public static void OpenResults() => EditorSceneManager.OpenScene("Assets/Scenes/Results.unity");
    }
}
#endif
