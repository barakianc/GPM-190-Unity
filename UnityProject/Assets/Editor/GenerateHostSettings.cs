using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class GenerateHostSettings
{
    [MenuItem("GPM-190/Generate Host Rendering Settings")]
    public static void Generate()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Settings"))
        {
            AssetDatabase.CreateFolder("Assets", "Settings");
        }

        var desktop = CreatePipelineAsset("URP_Desktop_High", "Renderer_Desktop_High", false);
        CreatePipelineAsset("URP_WebGL_Balanced", "Renderer_WebGL_Balanced", true);

        GraphicsSettings.defaultRenderPipeline = desktop;
        QualitySettings.renderPipeline = desktop;
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    public static void ConfigureBuildScenes()
    {
        const string sampleRoot = "Assets/Samples/GPM-190 Level Design Starter Kit/1.0.0/2D & 3D Spatial Metrics Gyms";
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{sampleRoot}/00_MetricsGym_2D.unity", true),
            new EditorBuildSettingsScene($"{sampleRoot}/01_MetricsGym_3D.unity", true),
            new EditorBuildSettingsScene($"{sampleRoot}/02_Level_Sandbox.unity", true)
        };
    }

    private static UniversalRenderPipelineAsset CreatePipelineAsset(string assetName, string rendererName, bool webGl)
    {
        var assetPath = $"Assets/Settings/{assetName}.asset";
        if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath) is { } existing)
        {
            return existing;
        }

        var rendererPath = $"Assets/Settings/{rendererName}.asset";
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
        if (renderer == null)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            renderer.name = rendererName;
            AssetDatabase.CreateAsset(renderer, rendererPath);
        }

        var pipeline = UniversalRenderPipelineAsset.Create(renderer);
        pipeline.name = assetName;
        AssetDatabase.CreateAsset(pipeline, assetPath);

        if (webGl)
        {
            var serializedPipeline = new SerializedObject(pipeline);
            SetInt(serializedPipeline, "m_MSAA", 2);
            SetInt(serializedPipeline, "m_ShadowCascadeCount", 2);
            SetFloat(serializedPipeline, "m_ShadowDistance", 40f);
            serializedPipeline.ApplyModifiedPropertiesWithoutUndo();
        }

        return pipeline;
    }

    private static void SetInt(SerializedObject serializedObject, string propertyName, int value)
    {
        var property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new System.InvalidOperationException($"URP property '{propertyName}' was not found.");
        }

        property.intValue = value;
    }

    private static void SetFloat(SerializedObject serializedObject, string propertyName, float value)
    {
        var property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            throw new System.InvalidOperationException($"URP property '{propertyName}' was not found.");
        }

        property.floatValue = value;
    }
}