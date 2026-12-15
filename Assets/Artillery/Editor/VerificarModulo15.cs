using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Verificaciones reproducibles de los requisitos de la actividad.</summary>
public static class VerificarModulo15
{
    private const string Clave = "Artillery.VerificacionEnCurso";
    private static readonly List<string> resultados = new List<string>();
    private static readonly List<string> errores = new List<string>();
    private static double inicio;
    private static bool capturaSolicitada;

    public static void CrearYProbar()
    {
        CrearModulo15.Crear();
        Validar();
        SessionState.SetBool(Clave, true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("Artillery/Validar escena actual")]
    public static void Validar()
    {
        resultados.Clear();
        Comprobar(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path == CrearModulo15.Escena,
            "La escena Artillery está abierta.");
        Comprobar(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset,
            "Universal Render Pipeline está asignado y activo.");
        foreach (string nombre in new[] { "Canon", "BarreraMadera", "ObstaculoPiedra", "Fortaleza" })
            Comprobar(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Artillery/Prefabs/{nombre}.prefab") != null,
                $"El prefab {nombre} está guardado.");
        ControlCanon canon = Object.FindFirstObjectByType<ControlCanon>();
        Comprobar(canon != null && canon.Boca != null && canon.EjeElevacion != null,
            "El cañón tiene asignados el eje y la boca.");
        Comprobar(Camera.main.orthographic && Vector3.Dot(Camera.main.transform.forward, Vector3.forward) > .999f,
            "La cámara lateral es perpendicular al plano de apuntado XY.");
        canon.EstablecerAngulo(-100);
        Comprobar(Mathf.Approximately(canon.Angulo, 10), "El límite inferior de apuntado es 10 grados.");
        canon.EstablecerAngulo(150);
        Comprobar(Mathf.Approximately(canon.Angulo, 80), "El límite superior de apuntado es 80 grados.");
        canon.ApuntarHacia(canon.EjeElevacion.position + new Vector3(4, 4, 0));
        Comprobar(Mathf.Abs(canon.Angulo - 45) < .01f, "Apuntar hacia un punto diagonal produce 45 grados.");
        Comprobar(Mathf.Abs(Vector3.Dot(canon.EjeElevacion.right, Camera.main.transform.forward)) < .001f,
            "El giro del cañón permanece en una única dimensión del plano de pantalla.");
        canon.EstablecerAngulo(40);
        Comprobar(GameObject.Find("장애물").GetComponentsInChildren<Collider>().Length > 2 &&
            GameObject.Find("성채").GetComponentsInChildren<Collider>().Length > 2,
            "Los obstáculos y la fortaleza tienen colisiones preparadas.");
        var objetos = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(r => r.GetComponentsInChildren<Transform>(true));
        Comprobar(objetos.All(t => t.name == nameof(AdministradorJuego) || !Regex.IsMatch(t.name, "[a-zA-Z]")),
            "Hierarchy conserva los nombres coreanos y AdministradorJuego usa el nombre del enunciado.");
        Comprobar(objetos.All(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0),
            "La escena no tiene componentes con scripts perdidos.");
        string inicial = File.Exists(ConfigurarModulo18.Inicio) ? ConfigurarModulo18.Inicio : CrearModulo15.Escena;
        Comprobar(EditorBuildSettings.scenes[0].enabled && EditorBuildSettings.scenes[0].path == inicial &&
            EditorBuildSettings.scenes.Any(s => s.enabled && s.path == CrearModulo15.Escena),
            "La compilación incluye el juego y empieza en la escena inicial correspondiente al módulo.");
        GuardarInforme();
        Debug.Log("Validación del módulo 15 superada.");
    }

    [InitializeOnLoadMethod]
    private static void SeguirPrueba()
    {
        if (!SessionState.GetBool(Clave, false)) return;
        inicio = EditorApplication.timeSinceStartup;
        Application.logMessageReceived += RevisarLog;
        EditorApplication.update += VerificarPlay;
    }

    private static void RevisarLog(string mensaje, string traza, LogType tipo)
    {
        if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert) errores.Add(mensaje);
    }

    private static void VerificarPlay()
    {
        try
        {
            if (EditorApplication.timeSinceStartup - inicio > 45) throw new TimeoutException("La escena no terminó de iniciar.");
            if (!EditorApplication.isPlaying || Time.frameCount < 12) return;
            if (!capturaSolicitada)
            {
                Validar();
                Comprobar(Object.FindFirstObjectByType<ControlCanon>().isActiveAndEnabled,
                    "El controlador está activo en Play.");
                Directory.CreateDirectory("Documentation");
                CapturarConInterfaz();
                capturaSolicitada = true;
                return;
            }
            if (Time.frameCount < 30 || !File.Exists("Documentation/Artillery.png")) return;
            Comprobar(errores.Count == 0, "La escena se ejecuta en Play sin errores de consola.");
            GuardarInforme();
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= VerificarPlay;
            Application.logMessageReceived -= RevisarLog;
            EditorApplication.Exit(0);
        }
        catch (Exception error)
        {
            SessionState.SetBool(Clave, false);
            resultados.Add("FAIL " + error.Message);
            resultados.AddRange(errores);
            GuardarInforme();
            EditorApplication.Exit(1);
        }
    }

    [MenuItem("Artillery/Compilar Windows")]
    public static void CompilarWindows()
    {
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        BuildReport informe = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = "Builds/Windows/Artillery.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (informe.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("La compilación no se completó: " + informe.summary.result);
        Directory.CreateDirectory("Documentation");
        File.WriteAllText("Documentation/Compilacion.txt",
            $"Windows x64 compilado con Unity {Application.unityVersion}.\n" +
            $"Errores: {informe.summary.totalErrors}. Advertencias: {informe.summary.totalWarnings}.\n");
    }

    private static void Comprobar(bool condicion, string mensaje)
    {
        if (!condicion) throw new InvalidOperationException(mensaje);
        resultados.Add("PASS " + mensaje);
    }

    public static void CapturarConInterfaz(string ruta = "Documentation/Artillery.png")
    {
        Camera camara = Camera.main;
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        RenderMode modoAnterior = canvas.renderMode;
        Camera camaraAnterior = canvas.worldCamera;
        RenderTexture texturaAnterior = RenderTexture.active;
        RenderTexture destinoAnterior = camara.targetTexture;
        bool compilacionAsincrona = ShaderUtil.allowAsyncCompilation;
        float aspectoAnterior = camara.aspect;
        var destino = new RenderTexture(1600, 900, 24);
        var imagen = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        try
        {
            ShaderUtil.allowAsyncCompilation = false;
            camara.targetTexture = destino;
            camara.aspect = 1600f / 900;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camara;
            canvas.planeDistance = 1;
            CanvasScaler escalador = canvas.GetComponent<CanvasScaler>();
            escalador.enabled = false;
            escalador.enabled = true;
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(camara,
                new UniversalRenderPipeline.SingleCameraRequest { destination = destino });
            RenderTexture.active = destino;
            imagen.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0);
            imagen.Apply();
            File.WriteAllBytes(ruta, imagen.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = modoAnterior;
            canvas.worldCamera = camaraAnterior;
            camara.targetTexture = destinoAnterior;
            camara.aspect = aspectoAnterior;
            ShaderUtil.allowAsyncCompilation = compilacionAsincrona;
            RenderTexture.active = texturaAnterior;
            Object.Destroy(imagen);
            Object.Destroy(destino);
        }
    }

    private static void GuardarInforme()
    {
        Directory.CreateDirectory("Documentation");
        File.WriteAllLines("Documentation/Validacion.txt", resultados);
    }
}
