using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;

public static class FinalDeliveryBuild
{
    [MenuItem("Tools/El bosque te llama/Generar versión Windows x64")]
    public static void Windows()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Sal de Play antes de compilar.");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
        if (scenes.Length == 0) throw new InvalidOperationException("El perfil no tiene escenas habilitadas.");
        Directory.CreateDirectory("Build_Final");
        var report = BuildPipeline.BuildPlayer(scenes, "Build_Final/ElBosqueTeLlama.exe",
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Compilación Windows: {report.summary.result}.");
    }
}
