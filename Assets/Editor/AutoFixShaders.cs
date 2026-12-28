#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FurenShengyan.Demo.Editor
{
    /// <summary>
    /// [Unity Editor 自動修復工具] 首次開啟專案時自動檢查所有材質 Shader，
    /// 避免不同 Unity 6 子版本或渲染管線差異導致材質顯示洋紅色 (Error Shader)。
    /// </summary>
    [InitializeOnLoad]
    public static class AutoFixShaders
    {
        private const string SessionKey = "FurenDemo_ShadersChecked_v3";

        static AutoFixShaders()
        {
            EditorApplication.delayCall += () =>
            {
                if (!SessionState.GetBool(SessionKey, false))
                {
                    SessionState.SetBool(SessionKey, true);
                    RepairMaterialsInternal(silentIfClean: true);
                }
            };
        }

        [MenuItem("Tools/Furen Presentation/Repair All Materials & Shaders")]
        public static void RepairMaterialsMenu()
        {
            RepairMaterialsInternal(silentIfClean: false);
        }

        private static void RepairMaterialsInternal(bool silentIfClean)
        {
            bool usingSrp = GraphicsSettings.currentRenderPipeline != null;
            Shader standardShader = usingSrp
                ? (Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
                : (Shader.Find("Standard") ?? Shader.Find("Legacy Shaders/Diffuse"));
            Shader particleShader = usingSrp
                ? (Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default"))
                : (Shader.Find("Sprites/Default") ?? Shader.Find("Legacy Shaders/Particles/Alpha Blended") ?? standardShader);

            if (standardShader == null)
            {
                Debug.LogWarning("[Furen Demo] Could not locate a valid Lit/Standard shader.");
                return;
            }

            string[] matGuids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Materials", "Assets/Effects" });
            int fixedCount = 0;

            foreach (string guid in matGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null) continue;

                bool isEffect = path.StartsWith("Assets/Effects/");
                bool wrongEffectShader = isEffect && (mat.shader == null || mat.shader.name == "UI/Default" || mat.shader.name == "Hidden/InternalErrorShader" || !mat.shader.isSupported);
                bool wrongStdShader = !isEffect && (mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader" || !mat.shader.isSupported || (usingSrp && mat.shader.name == "Standard"));

                if (!wrongEffectShader && !wrongStdShader) continue;

                Color savedColor = mat.HasProperty("_Color") ? mat.GetColor("_Color")
                    : (mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.white);
                Color savedEmission = mat.HasProperty("_EmissionColor") ? mat.GetColor("_EmissionColor") : Color.black;
                bool isTransparent = mat.name.StartsWith("Mat_Range") || mat.name.StartsWith("Mat_SkillGold");

                mat.shader = isEffect ? particleShader : standardShader;

                if (mat.HasProperty("_Color")) mat.SetColor("_Color", savedColor);
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", savedColor);
                if (mat.HasProperty("_EmissionColor") && savedEmission.maxColorComponent > 0.01f)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", savedEmission);
                }

                if (!isEffect && isTransparent && mat.shader.name == "Standard")
                {
                    mat.SetFloat("_Mode", 2f); // Fade
                    mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    mat.renderQueue = 3000;
                }

                EditorUtility.SetDirty(mat);
                fixedCount++;
            }

            if (fixedCount > 0)
            {
                AssetDatabase.SaveAssets();
                SceneView.RepaintAll();
                Debug.Log($"[Furen Demo] Auto-repaired {fixedCount} material(s) (SRP={usingSrp}, Lit='{standardShader.name}', Particle='{particleShader.name}').");
            }
            else if (!silentIfClean)
            {
                EditorUtility.DisplayDialog("Furen Shader Check", $"All {matGuids.Length} materials are valid (zero error/magenta shaders).", "OK");
            }
        }
    }
}
#endif
