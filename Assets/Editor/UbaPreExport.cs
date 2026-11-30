using UnityEditor;

namespace F1Sim.Editor
{
    public static class UbaPreExport
    {
        public static void EnsurePrototypeScene()
        {
            const string scenePath = "Assets/F1Sim2026/Prototype.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            {
                PrototypeSceneBuilder.Build();
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        }
    }
}
