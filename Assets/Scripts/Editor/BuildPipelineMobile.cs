#if UNITY_EDITOR
using UnityEditor;
using System;
using System.IO;
using UnityEngine;

public static class BuildPipelineMobile
{
    public static void PrepareAndBuildAndroid()
    {
        Debug.Log("--- INICIANDO PROCESSO DE CONVERSÃO PARA MOBILE (ANDROID) ---");

        // 1. Força a Unity a mudar o Target para Android (Conversão de Texturas/Shaders)
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        // 2. Configurações básicas de Otimização Mobile
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; // Obrigatório para Google Play
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

        // 3. Coleta as cenas ativas do projeto
        string[] scenes = GetActiveBuildScenes();
        if (scenes.Length == 0)
        {
            Console.WriteLine("[ERRO] Nenhuma cena encontrada nas configurações de build.");
            EditorApplication.Exit(1);
        }

        // 4. Configura o output
        string buildPath = "build/Android";
        Directory.CreateDirectory(buildPath);
        string apkPath = Path.Combine(buildPath, "OpenShapesAndBeats.apk");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        // 5. Executa o build pesado
        var report = BuildPipeline.BuildPlayer(options);
        
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("--- BUILD ANDROID CONCLUÍDO COM SUCESSO! ---");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError("[ERRO] Falha na compilação do APK.");
            EditorApplication.Exit(1);
        }
    }

    private static string[] GetActiveBuildScenes()
    {
        var scenes = EditorBuildSettings.scenes;
        System.Collections.Generic.List<string> activeScenes = new System.Collections.Generic.List<string>();
        foreach (var scene in scenes)
        {
            if (scene.enabled) activeScenes.Add(scene.path);
        }
        return activeScenes.ToArray();
    }
}
#endif
