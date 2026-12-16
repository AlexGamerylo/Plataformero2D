using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Revisa la escena y genera el .exe desde el menú o desde la línea de comandos.</summary>
public static class BuildJuego
{
    const string Escena = "Assets/Scenes/Nivel1.unity";

    /// <summary>Comprueba coleccionables, GameManager y música; lanza una excepción si falta algo.</summary>
    [MenuItem("Plataformero/Revisar escena")]
    public static void Revisar()
    {
        EditorSceneManager.OpenScene(Escena);
        int errores = 0;

        var coleccionables = Object.FindObjectsByType<Collectible>(FindObjectsSortMode.None);
        Debug.Log("[Revision] Coleccionables: " + coleccionables.Length);
        if (coleccionables.Length < 5) { Debug.LogError("[Revision] Faltan coleccionables (minimo 5)"); errores++; }
        foreach (var c in coleccionables)
        {
            var col = c.GetComponent<Collider2D>();
            if (col == null || !col.isTrigger) { Debug.LogError("[Revision] " + c.name + " no tiene Is Trigger"); errores++; }
        }

        var gm = Object.FindFirstObjectByType<GameManager>();
        if (gm == null) { Debug.LogError("[Revision] No hay GameManager"); errores++; }
        else
        {
            if (gm.scoreText == null) { Debug.LogError("[Revision] scoreText sin asignar"); errores++; }
            if (gm.vidasText == null) { Debug.LogError("[Revision] vidasText sin asignar"); errores++; }
        }

        var cam = Camera.main;
        var musica = cam != null ? cam.GetComponent<AudioSource>() : null;
        if (musica == null || musica.clip == null) { Debug.LogError("[Revision] La camara no tiene musica"); errores++; }
        else Debug.Log("[Revision] Musica: " + musica.clip.name + " loop=" + musica.loop + " playOnAwake=" + musica.playOnAwake);

        if (errores > 0) throw new System.Exception("[Revision] " + errores + " problema(s)");
        Debug.Log("[Revision] Todo OK");
    }

    /// <summary>Revisa la escena y genera Build/Plataformero2D/Plataformero2D.exe.</summary>
    [MenuItem("Plataformero/Generar build Windows")]
    public static void Build()
    {
        Revisar();
        Directory.CreateDirectory("Build");
        var opciones = new BuildPlayerOptions
        {
            scenes = new[] { Escena },
            locationPathName = "Build/Plataformero2D/Plataformero2D.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var reporte = BuildPipeline.BuildPlayer(opciones);
        Debug.Log("[Build] Resultado: " + reporte.summary.result + " (" + reporte.summary.totalSize / (1024 * 1024) + " MB)");
        if (reporte.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("[Build] Fallo el build");
    }
}
