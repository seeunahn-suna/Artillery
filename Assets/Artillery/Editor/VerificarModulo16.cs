using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Prueba de integración del singleton y de los disparos reales en Play.</summary>
public static class VerificarModulo16
{
    private const string Clave = "Artillery.Modulo16.Prueba";
    private const string Informe = "Documentation/ValidacionModulo16.txt";
    private static readonly List<string> resultados = new List<string>();
    private static readonly List<string> errores = new List<string>();
    private static double inicio;
    private static int paso, frame;
    private static float ultimoDisparo;
    private static AdministradorJuego administrador;
    private static ControlCanon canon;
    private static Rigidbody primerProyectil;
    private static Vector3 posicionInicial, velocidadInicial;
    private static GameObject duplicado;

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
        Application.logMessageReceived += RegistrarLog;
        EditorApplication.update += Revisar;
    }

    private static void Revisar()
    {
        try
        {
            if (EditorApplication.timeSinceStartup - inicio > 60) throw new TimeoutException("Prueba " + paso);
            if (!EditorApplication.isPlaying || Time.frameCount < 10) return;
            switch (paso)
            {
                case 0:
                    VerificarModulo15.Validar();
                    resultados.AddRange(File.ReadAllLines("Documentation/Validacion.txt"));
                    administrador = AdministradorJuego.Instancia;
                    canon = Object.FindFirstObjectByType<ControlCanon>();
                    Comprobar(administrador != null && administrador.name == nameof(AdministradorJuego),
                        "El GameObject AdministradorJuego tiene el singleton asignado.");
                    Comprobar(administrador.DisparosPorJuego == 5 && administrador.DisparosRealizados == 0 &&
                        administrador.DisparosRestantes == 5, "La sesión comienza con cinco disparos disponibles.");
                    var datos = new SerializedObject(canon);
                    SerializedProperty campo = datos.FindProperty("prefabProyectil");
                    Object prefab = campo.objectReferenceValue;
                    campo.objectReferenceValue = null;
                    datos.ApplyModifiedPropertiesWithoutUndo();
                    Comprobar(!canon.IntentarDisparar() && administrador.DisparosRealizados == 0,
                        "Un cañón sin proyectil asignado no consume munición.");
                    campo.objectReferenceValue = prefab;
                    datos.ApplyModifiedPropertiesWithoutUndo();
                    administrador.DisparosPorJuego = -3;
                    Comprobar(administrador.DisparosPorJuego == 0 && administrador.DisparosRestantes == 0 &&
                        !canon.IntentarDisparar(), "El setter evita presupuestos negativos y un límite cero bloquea los disparos.");
                    administrador.DisparosPorJuego = 5;
                    frame = Time.frameCount;
                    paso++;
                    break;
                case 1:
                    if (Time.frameCount - frame < 3) return;
                    VerificarModulo15.CapturarConInterfaz("Documentation/Modulo16.png");
                    Comprobar(canon.IntentarDisparar(), "El cañón lanza un proyectil con munición disponible.");
                    primerProyectil = Proyectiles().Single();
                    posicionInicial = primerProyectil.position;
                    velocidadInicial = primerProyectil.velocity;
                    Comprobar(Vector3.Dot(velocidadInicial.normalized, canon.EjeElevacion.right) > .999f,
                        "El proyectil sale en la dirección del cañón.");
                    duplicado = new GameObject(nameof(AdministradorJuego));
                    duplicado.AddComponent<AdministradorJuego>();
                    frame = Time.frameCount;
                    paso++;
                    break;
                case 2:
                    if (Time.frameCount - frame < 5) return;
                    Comprobar(duplicado == null && AdministradorJuego.Instancia == administrador &&
                        Object.FindObjectsByType<AdministradorJuego>(FindObjectsSortMode.None).Length == 1 &&
                        administrador.DisparosRealizados == 1, "Una instancia duplicada se elimina y no repone los disparos gastados.");
                    Comprobar(primerProyectil.position.x > posicionInicial.x && primerProyectil.velocity.y < velocidadInicial.y &&
                        Mathf.Abs(primerProyectil.position.z - posicionInicial.z) < .001f,
                        "El proyectil avanza, cae por gravedad y permanece en el plano XY.");
                    ultimoDisparo = Time.time;
                    paso++;
                    break;
                case 3:
                    if (Time.time - ultimoDisparo < .15f) return;
                    if (administrador.DisparosRealizados < administrador.DisparosPorJuego)
                    {
                        int antes = administrador.DisparosRealizados;
                        Comprobar(canon.IntentarDisparar() && administrador.DisparosRealizados == antes + 1,
                            $"El disparo {antes + 1} consume exactamente una unidad de munición.");
                        ultimoDisparo = Time.time;
                        return;
                    }
                    int cantidad = Proyectiles().Length;
                    Comprobar(cantidad == 5 && administrador.DisparosRealizados == 5 && administrador.DisparosRestantes == 0,
                        "Cinco disparos generan cinco proyectiles y agotan la munición.");
                    Comprobar(!canon.IntentarDisparar() && Proyectiles().Length == cantidad && administrador.DisparosRealizados == 5,
                        "El sexto intento no genera un proyectil ni altera el contador.");
                    Comprobar(Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Single(t => t.name == "남은 포탄").text == "0 / 5",
                        "La interfaz muestra cero disparos restantes.");
                    VerificarModulo15.CapturarConInterfaz("Documentation/Modulo16Agotado.png");
                    SceneManager.LoadScene(0);
                    frame = Time.frameCount;
                    paso++;
                    break;
                case 4:
                    if (Time.frameCount - frame < 6) return;
                    canon = Object.FindFirstObjectByType<ControlCanon>();
                    Comprobar(AdministradorJuego.Instancia == administrador &&
                        Object.FindObjectsByType<AdministradorJuego>(FindObjectsSortMode.None).Length == 1,
                        "Recargar la escena conserva una única instancia del administrador.");
                    Comprobar(administrador.DisparosRestantes == 0 && !canon.IntentarDisparar() && Proyectiles().Length == 0,
                        "Recargar la escena durante la sesión no concede disparos adicionales.");
                    Comprobar(errores.Count == 0, "El recorrido completo se ejecuta sin errores de consola.");
                    Terminar(null);
                    break;
            }
        }
        catch (Exception error) { Terminar(error); }
    }

    private static Rigidbody[] Proyectiles() => Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None)
        .Where(r => r.name == "포탄").ToArray();

    private static void Comprobar(bool condicion, string mensaje)
    {
        if (!condicion) throw new InvalidOperationException(mensaje);
        resultados.Add("PASS " + mensaje);
    }

    private static void RegistrarLog(string mensaje, string traza, LogType tipo)
    {
        if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert) errores.Add(mensaje);
    }

    private static void Terminar(Exception error)
    {
        SessionState.SetBool(Clave, false);
        EditorApplication.update -= Revisar;
        Application.logMessageReceived -= RegistrarLog;
        if (error != null) resultados.Add("FAIL " + error.Message);
        resultados.AddRange(errores);
        Directory.CreateDirectory("Documentation");
        File.WriteAllLines(Informe, resultados);
        EditorApplication.Exit(error == null ? 0 : 1);
    }
}
