using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Revisa la integración real: disparo, audio, primer impacto, partículas y limpieza.</summary>
public static class VerificarModulo17
{
    private const string Clave = "Artillery.Modulo17.Prueba";
    private static readonly List<string> resultados = new List<string>();
    private static readonly List<string> errores = new List<string>();
    private static double inicio;
    private static int paso;
    private static float disparo, impacto;
    private static ControlCanon canon;
    private static AudioSource fuente;
    private static GameObject explosion;
    private static bool capturaBala;

    public static void Probar()
    {
        EditorSceneManager.OpenScene(CrearModulo15.Escena);
        SessionState.SetBool(Clave, true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Continuar()
    {
        if (!SessionState.GetBool(Clave, false)) return;
        inicio = EditorApplication.timeSinceStartup;
        Application.logMessageReceived += Registrar;
        EditorApplication.update += Revisar;
    }

    private static void Revisar()
    {
        try
        {
            if (EditorApplication.timeSinceStartup - inicio > 70) throw new TimeoutException("Prueba " + paso);
            if (!EditorApplication.isPlaying || Time.frameCount < 12) return;
            switch (paso)
            {
                case 0:
                    VerificarModulo15.Validar();
                    resultados.AddRange(File.ReadAllLines("Documentation/Validacion.txt"));
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Artillery/Prefabs/Proyectil.prefab");
                    Material material = prefab.GetComponent<Renderer>().sharedMaterial;
                    Comprobar(AssetDatabase.GetAssetPath(material.shader) == ConfigurarModulo17.Grafo &&
                        !ShaderUtil.ShaderHasError(material.shader), "La bala utiliza el Shader Graph y no tiene errores de shader.");
                    Comprobar(prefab.GetComponent<ImpactoProyectil>() != null && prefab.GetComponentInChildren<TrailRenderer>() != null,
                        "El prefab tiene asignados el impacto y la estela.");
                    GameObject efecto = AssetDatabase.LoadAssetAtPath<GameObject>(ConfigurarModulo17.Explosion);
                    ParticleSystem[] sistemas = efecto.GetComponentsInChildren<ParticleSystem>();
                    Comprobar(sistemas.Length == 3 && sistemas.All(p => !p.main.loop && p.emission.burstCount > 0),
                        "La explosión propia combina tres emisores de una sola ráfaga.");
                    Comprobar(AssetDatabase.GetDependencies(ConfigurarModulo17.Explosion).Contains(ConfigurarModulo17.Textura),
                        "El efecto utiliza la textura descargada de OpenGameArt.");
                    canon = Object.FindFirstObjectByType<ControlCanon>();
                    fuente = canon.GetComponent<AudioSource>();
                    Comprobar(fuente != null && fuente.clip != null && !fuente.playOnAwake && fuente.volume > 0 && !fuente.isPlaying,
                        "AudioSource tiene el sonido de cañón y no lo reproduce al iniciar.");
                    float[] muestras = new float[fuente.clip.samples * fuente.clip.channels];
                    Comprobar(fuente.clip.GetData(muestras, 0) && muestras.Any(v => Mathf.Abs(v) > .001f),
                        "El clip importado contiene muestras de audio no silenciosas.");
                    canon.EstablecerAngulo(10);
                    Comprobar(canon.IntentarDisparar() && fuente.isPlaying, "Un disparo permitido lanza la bala y reproduce el AudioSource.");
                    disparo = Time.time;
                    paso++;
                    break;
                case 1:
                    if (!capturaBala && Time.time - disparo > .12f)
                    {
                        VerificarModulo15.CapturarConInterfaz("Documentation/Modulo17Bala.png");
                        capturaBala = true;
                    }
                    explosion = Explosiones().FirstOrDefault();
                    if (explosion == null)
                    {
                        if (Time.time - disparo > 3) throw new InvalidOperationException("La bala no produjo una explosión al impactar.");
                        return;
                    }
                    impacto = Time.time;
                    paso++;
                    break;
                case 2:
                    if (Time.time - impacto < .1f) return;
                    Comprobar(Explosiones().Length == 1 &&
                        Object.FindObjectsByType<ImpactoProyectil>(FindObjectsSortMode.None).Length == 0,
                        "El primer impacto crea una explosión y retira la bala.");
                    Comprobar(explosion.GetComponentsInChildren<ParticleSystem>().Sum(p => p.particleCount) > 0,
                        "La explosión emite partículas visibles después del impacto.");
                    VerificarModulo15.CapturarConInterfaz("Documentation/Modulo17Explosion.png");
                    AdministradorJuego.Instancia.DisparosPorJuego = 1;
                    fuente.Stop();
                    Comprobar(!canon.IntentarDisparar() && !fuente.isPlaying && AdministradorJuego.Instancia.DisparosRealizados == 1,
                        "Sin munición no aparece otra bala ni vuelve a reproducirse el audio.");
                    paso++;
                    break;
                case 3:
                    if (Time.time - impacto < 2.8f) return;
                    Comprobar(Explosiones().Length == 0 && Object.FindObjectsByType<TrailRenderer>(FindObjectsSortMode.None).Length == 0,
                        "La explosión y la estela se eliminan al terminar el efecto.");
                    Comprobar(AdministradorJuego.Instancia.DisparosRestantes == 0,
                        "Eliminar los efectos no repone la munición de la sesión.");
                    Comprobar(errores.Count == 0, "El recorrido de disparo, audio e impacto no genera errores de consola.");
                    Terminar(null);
                    break;
            }
        }
        catch (Exception error) { Terminar(error); }
    }

    private static GameObject[] Explosiones() => Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)
        .Where(p => p.name == "폭발").Select(p => p.gameObject).ToArray();

    private static void Comprobar(bool valido, string mensaje)
    {
        if (!valido) throw new InvalidOperationException(mensaje);
        resultados.Add("PASS " + mensaje);
    }

    private static void Registrar(string mensaje, string traza, LogType tipo)
    {
        if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert) errores.Add(mensaje);
    }

    private static void Terminar(Exception error)
    {
        SessionState.SetBool(Clave, false);
        EditorApplication.update -= Revisar;
        Application.logMessageReceived -= Registrar;
        if (error != null) resultados.Add("FAIL " + error.Message);
        resultados.AddRange(errores);
        Directory.CreateDirectory("Documentation");
        File.WriteAllLines("Documentation/ValidacionModulo17.txt", resultados);
        EditorApplication.Exit(error == null ? 0 : 1);
    }
}
