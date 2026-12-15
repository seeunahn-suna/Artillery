using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Recorre menús y partidas reales, inyectando estados de teclado, ratón y mando.</summary>
public static class VerificarModulo18
{
    private const string Clave = "Artillery.Modulo18.Prueba";
    private static readonly List<string> resultados = new List<string>(), errores = new List<string>();
    private static int paso;
    private static double inicio, reloj;
    private static float fuerzaAnterior, anguloAnterior;
    private static Keyboard teclado;
    private static Gamepad mando;
    private static Mouse raton;
    private static InputSettings ajustesOriginales;
    private static ControlCanon canon;
    private static PartidaArtillery partida;
    private static bool persistenciaComprobada;

    public static void Probar()
    {
        EditorSceneManager.OpenScene(ConfigurarModulo18.Inicio);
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

    private static double Transcurrido => EditorApplication.timeSinceStartup - reloj;
    private static void Siguiente()
    {
        paso++; reloj = EditorApplication.timeSinceStartup;
        Directory.CreateDirectory("Documentation");
        File.WriteAllLines("Documentation/ValidacionModulo18.txt", resultados);
        Debug.Log("Verificación módulo 18: paso " + paso);
    }

    private static void Revisar()
    {
        try
        {
            if (EditorApplication.timeSinceStartup - inicio > 100) throw new TimeoutException("Paso " + paso);
            if (!EditorApplication.isPlaying || Time.frameCount < 12) return;
            switch (paso)
            {
                case 0:
                    Comprobar(EditorBuildSettings.scenes.Length == 2 && EditorBuildSettings.scenes[0].path == ConfigurarModulo18.Inicio,
                        "Inicio es la primera escena de la compilación; Artillery es la segunda.");
                    Comprobar(EventSystem.current.currentInputModule is InputSystemUIInputModule, "Los menús usan InputSystemUIInputModule.");
                    var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ConfigurarModulo18.Entradas);
                    Comprobar(asset.FindAction("Canon/ModificarFuerza", true).bindings.Count >= 5 && asset.FindAction("Canon/Disparar", true).bindings.Count == 3,
                        "El asset editable contiene ModificarFuerza y disparo para teclado, ratón y mando.");
                    Comprobar(File.ReadAllText("ProjectSettings/ProjectSettings.asset").Contains("activeInputHandler: 1"),
                        "El proyecto utiliza exclusivamente el nuevo Input System.");
                    ajustesOriginales = InputSystem.settings;
                    InputSystem.settings = Object.Instantiate(ajustesOriginales);
                    InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
                    InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    teclado = InputSystem.AddDevice<Keyboard>();
                    mando = InputSystem.AddDevice<Gamepad>();
                    raton = InputSystem.AddDevice<Mouse>();
                    Capturar("Modulo18Inicio");
                    var menu = Object.FindFirstObjectByType<MenuArtillery>();
                    Boton(menu, "조작 방법 버튼").onClick.Invoke();
                    Comprobar(GameObject.Find("조작 방법 화면") != null, "Cómo jugar abre sus instrucciones desde el botón guardado.");
                    Capturar("Modulo18Controles");
                    Boton(menu, "돌아가기 버튼").onClick.Invoke();
                    Teclas(Key.Enter);
                    EventSystem.current.currentInputModule.Process();
                    Siguiente();
                    break;
                case 1:
                    Teclas();
                    if (SceneManager.GetActiveScene().name != PartidaArtillery.EscenaJuego) return;
                    if (Transcurrido < .3) return;
                    partida = Object.FindFirstObjectByType<PartidaArtillery>();
                    canon = Object.FindFirstObjectByType<ControlCanon>();
                    Comprobar(partida != null && AdministradorJuego.Instancia.DisparosRestantes == 5,
                        "Confirmar Jugar con teclado carga una partida de cinco disparos.");
                    Comprobar(!EventSystem.current.sendNavigationEvents, "Durante el juego el stick izquierdo no navega ni modifica el Slider seleccionado.");
                    Comprobar(canon.GetComponentInChildren<Canvas>().renderMode == RenderMode.WorldSpace &&
                        canon.GetComponentInChildren<Canvas>().transform.position.y > canon.Boca.position.y,
                        "El Canvas con Slider está situado encima del cañón.");
                    var shader = AssetDatabase.LoadAssetAtPath<Shader>(ConfigurarModulo17.Grafo);
                    Comprobar(!ShaderUtil.ShaderHasError(shader), "El Shader Graph del módulo 17 sigue compilando.");
                    fuerzaAnterior = canon.Fuerza;
                    Teclas(Key.W);
                    Siguiente();
                    break;
                case 2:
                    if (Transcurrido < .35) return;
                    Teclas();
                    Comprobar(canon.Fuerza > fuerzaAnterior && Mathf.Approximately(canon.Fuerza, canon.GetComponentInChildren<Slider>().value),
                        "La InputAction ModificarFuerza aumenta la fuerza con W y actualiza el Slider.");
                    fuerzaAnterior = canon.Fuerza; anguloAnterior = canon.Angulo;
                    EstadoMando(new GamepadState { leftStick = new Vector2(.8f, 0), rightStick = new Vector2(0, -.8f) });
                    Siguiente();
                    break;
                case 3:
                    if (Transcurrido < .35) return;
                    EstadoMando(new GamepadState());
                    Comprobar(canon.Angulo > anguloAnterior && canon.Fuerza < fuerzaAnterior,
                        "Ambos sticks del mando modifican ángulo y fuerza.");
                    canon.EstablecerFuerza(100);
                    Comprobar(Mathf.Approximately(canon.Fuerza, 30), "La fuerza tiene un límite superior de 30.");
                    canon.EstablecerFuerza(-100);
                    Comprobar(Mathf.Approximately(canon.Fuerza, 12), "La fuerza tiene un límite inferior de 12.");
                    canon.GetComponentInChildren<Slider>().value = 22;
                    Comprobar(Mathf.Approximately(canon.Fuerza, 22), "Cambiar el Slider también cambia la fuerza utilizada por el cañón.");
                    Capturar("Modulo18Partida");
                    canon.EstablecerAngulo(10);
                    EstadoMando(new GamepadState().WithButton(GamepadButton.South));
                    Comprobar(AdministradorJuego.Instancia.DisparosRealizados == 1 && partida.ProyectilesActivos == 1,
                        "X/A del mando lanza exactamente una bala y consume un disparo.");
                    var bala = Object.FindFirstObjectByType<ImpactoProyectil>();
                    Comprobar(Mathf.Abs(bala.GetComponent<Rigidbody>().velocity.magnitude - canon.Fuerza) < .01f,
                        "La velocidad inicial del Rigidbody corresponde al valor actual de fuerza.");
                    Comprobar(canon.GetComponent<AudioSource>().isPlaying, "El disparo conserva el sonido del módulo 17.");
                    Comprobar(!canon.IntentarDisparar(), "No se puede lanzar otra bala mientras hay una en vuelo.");
                    EstadoMando(new GamepadState());
                    Teclas(Key.Escape);
                    Comprobar(partida.Estado == EstadoArtillery.Pausa && Time.timeScale == 0, "Escape abre la pausa y detiene la simulación.");
                    fuerzaAnterior = canon.Fuerza; anguloAnterior = canon.Angulo;
                    Capturar("Modulo18Pausa");
                    Teclas(Key.W, Key.D);
                    Siguiente();
                    break;
                case 4:
                    if (Transcurrido < .25) return;
                    Comprobar(Mathf.Approximately(canon.Fuerza, fuerzaAnterior) && Mathf.Approximately(canon.Angulo, anguloAnterior) && !canon.IntentarDisparar(),
                        "En pausa no cambia el cañón ni se consume munición.");
                    Teclas();
                    Teclas(Key.Escape);
                    Comprobar(partida.Estado == EstadoArtillery.Jugando && Time.timeScale == 1, "Escape reanuda la partida.");
                    Teclas();
                    Siguiente();
                    break;
                case 5:
                    var explosion = Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).FirstOrDefault(p => p.name == "폭발");
                    if (explosion == null) { if (Transcurrido > 4) throw new Exception("No hubo explosión contra la madera"); return; }
                    Comprobar(explosion.GetComponentsInChildren<ParticleSystem>().Length == 3, "El impacto sigue generando fuego, chispas y humo.");
                    Capturar("Modulo18Impacto");
                    Siguiente();
                    break;
                case 6:
                    if (partida.ProyectilesActivos != 0) return;
                    if (AdministradorJuego.Instancia.DisparosRestantes > 1)
                    {
                        canon.EstablecerAngulo(10); canon.EstablecerFuerza(22); canon.IntentarDisparar();
                        return;
                    }
                    Comprobar(partida.Estado == EstadoArtillery.Jugando && AdministradorJuego.Instancia.DisparosRestantes == 1,
                        "Cuatro impactos contra la madera permiten continuar hasta la quinta bala.");
                    canon.EstablecerAngulo(80); canon.EstablecerFuerza(12);
                    InputSystem.QueueStateEvent(raton, new MouseState().WithButton(MouseButton.Right)); InputSystem.Update();
                    Comprobar(AdministradorJuego.Instancia.DisparosRestantes == 0 && partida.Estado == EstadoArtillery.Jugando && partida.ProyectilesActivos == 1,
                        "El clic derecho funciona y gastar la última bala no declara una derrota prematura.");
                    InputSystem.QueueStateEvent(raton, new MouseState()); InputSystem.Update();
                    Siguiente();
                    break;
                case 7:
                    if (partida.Estado != EstadoArtillery.Derrota) { if (Transcurrido > 7) throw new Exception("No apareció derrota"); return; }
                    Comprobar(partida.ProyectilesActivos == 0 && !canon.IntentarDisparar(), "La derrota aparece después del último impacto y bloquea los disparos.");
                    canon.GetComponent<AudioSource>().Stop();
                    canon.IntentarDisparar();
                    Comprobar(!canon.GetComponent<AudioSource>().isPlaying, "El intento sin munición no vuelve a reproducir el sonido.");
                    Capturar("Modulo18Derrota");
                    AdministradorJuego.Instancia.DisparosPorJuego = 5;
                    Boton(partida, "다시 시작 버튼", "결과 화면").onClick.Invoke();
                    Siguiente();
                    break;
                case 8:
                    if (Transcurrido < .4) return;
                    partida = Object.FindFirstObjectByType<PartidaArtillery>(); canon = Object.FindFirstObjectByType<ControlCanon>();
                    Comprobar(partida.Estado == EstadoArtillery.Jugando && AdministradorJuego.Instancia.DisparosRestantes == 5 && Mathf.Approximately(canon.Fuerza, 22),
                        "Reintentar restablece la escena, fuerza y cinco disparos.");
                    canon.EstablecerAngulo(10); canon.IntentarDisparar();
                    Siguiente();
                    break;
                case 9:
                    if (partida.ProyectilesActivos != 0) return;
                    SceneManager.LoadScene(PartidaArtillery.EscenaJuego);
                    Siguiente();
                    break;
                case 10:
                    if (Transcurrido < .4) return;
                    partida = Object.FindFirstObjectByType<PartidaArtillery>(); canon = Object.FindFirstObjectByType<ControlCanon>();
                    if (!persistenciaComprobada)
                    {
                        Comprobar(AdministradorJuego.Instancia.DisparosRestantes == 4 && Object.FindObjectsByType<AdministradorJuego>(FindObjectsSortMode.None).Length == 1,
                            "Una recarga ordinaria mantiene la munición y una sola instancia del singleton.");
                        persistenciaComprobada = true;
                    }
                    if (partida.ProyectilesActivos != 0) return;
                    if (AdministradorJuego.Instancia.DisparosRestantes > 1)
                    {
                        canon.EstablecerAngulo(10); canon.EstablecerFuerza(22); canon.IntentarDisparar();
                        return;
                    }
                    canon.EstablecerAngulo(25); canon.EstablecerFuerza(22);
                    Teclas(Key.Space);
                    Comprobar(AdministradorJuego.Instancia.DisparosRestantes == 0 && partida.Estado == EstadoArtillery.Jugando,
                        "Espacio dispara con teclado después de haber utilizado mando y ratón.");
                    Teclas();
                    Siguiente();
                    break;
                case 11:
                    if (partida.Estado != EstadoArtillery.Victoria) { if (Transcurrido > 6) throw new Exception("No se alcanzó la fortaleza a 25 grados y fuerza 22"); return; }
                    Comprobar(AdministradorJuego.Instancia.DisparosRestantes == 0 && Object.FindFirstObjectByType<ObjetivoFortaleza>() == null,
                        "Un impacto físico en la fortaleza gana incluso con la última bala.");
                    Comprobar(!canon.IntentarDisparar() && Time.timeScale == 1, "La victoria bloquea nuevos disparos y deja terminar las partículas.");
                    Capturar("Modulo18Victoria");
                    Boton(partida, "처음 화면 버튼", "결과 화면").onClick.Invoke();
                    Siguiente();
                    break;
                case 12:
                    if (SceneManager.GetActiveScene().name != PartidaArtillery.EscenaInicio || Transcurrido < .3) return;
                    Comprobar(Time.timeScale == 1 && Object.FindFirstObjectByType<MenuArtillery>() != null, "El resultado permite volver al menú inicial.");
                    AdministradorJuego.Instancia.DisparosPorJuego = 5;
                    EstadoMando(new GamepadState().WithButton(GamepadButton.South));
                    EventSystem.current.currentInputModule.Process();
                    Siguiente();
                    break;
                case 13:
                    EstadoMando(new GamepadState());
                    if (SceneManager.GetActiveScene().name != PartidaArtillery.EscenaJuego || Transcurrido < .3) return;
                    partida = Object.FindFirstObjectByType<PartidaArtillery>(); canon = Object.FindFirstObjectByType<ControlCanon>();
                    Comprobar(AdministradorJuego.Instancia.DisparosRestantes == 5 && partida.ProyectilesActivos == 0,
                        "Confirmar Jugar con mando inicia otra partida sin un disparo involuntario.");
                    EstadoMando(new GamepadState().WithButton(GamepadButton.Start));
                    Comprobar(partida.Estado == EstadoArtillery.Pausa, "Start/Options del mando abre la pausa.");
                    EstadoMando(new GamepadState());
                    Boton(partida, "처음 화면 버튼", "일시 정지 화면").onClick.Invoke();
                    Siguiente();
                    break;
                case 14:
                    if (SceneManager.GetActiveScene().name != PartidaArtillery.EscenaInicio || Transcurrido < .3) return;
                    Comprobar(Time.timeScale == 1, "Salir de la pausa hacia el inicio restablece el tiempo.");
                    Comprobar(errores.Count == 0, "El recorrido completo no genera errores de consola.");
                    Terminar(null);
                    break;
            }
        }
        catch (Exception error) { Terminar(error); }
    }

    private static Button Boton(MonoBehaviour contexto, string nombre, string contenedor = null)
    {
        // Los controladores son objetos hermanos de sus Canvas.
        return Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Single(b => b.name == nombre && (contenedor == null || b.GetComponentsInParent<Transform>(true).Any(t => t.name == contenedor)));
    }

    private static void Teclas(params Key[] teclas) { InputSystem.QueueStateEvent(teclado, new KeyboardState(teclas)); InputSystem.Update(); }
    private static void EstadoMando(GamepadState estado) { InputSystem.QueueStateEvent(mando, estado); InputSystem.Update(); }
    private static void Comprobar(bool valido, string mensaje) { if (!valido) throw new InvalidOperationException(mensaje); resultados.Add("PASS " + mensaje); }
    private static void Registrar(string mensaje, string traza, LogType tipo) { if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert) errores.Add(mensaje); }

    public static void Capturar(string nombre)
    {
        Directory.CreateDirectory("Documentation");
        Camera camara = Camera.main;
        Canvas[] lienzos = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.renderMode == RenderMode.ScreenSpaceOverlay).ToArray();
        Camera[] camaras = lienzos.Select(c => c.worldCamera).ToArray();
        float[] distancias = lienzos.Select(c => c.planeDistance).ToArray();
        RenderTexture anterior = RenderTexture.active, destinoAnterior = camara.targetTexture;
        float aspecto = camara.aspect;
        bool asincrono = ShaderUtil.allowAsyncCompilation;
        var destino = new RenderTexture(1600, 900, 24);
        var imagen = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        try
        {
            ShaderUtil.allowAsyncCompilation = false;
            camara.targetTexture = destino; camara.aspect = 1600f / 900;
            foreach (Canvas canvas in lienzos)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camara; canvas.planeDistance = 1;
                var escala = canvas.GetComponent<CanvasScaler>(); if (escala != null) { escala.enabled = false; escala.enabled = true; }
            }
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(camara, new UniversalRenderPipeline.SingleCameraRequest { destination = destino });
            RenderTexture.active = destino;
            imagen.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); imagen.Apply();
            File.WriteAllBytes("Documentation/" + nombre + ".png", imagen.EncodeToPNG());
        }
        finally
        {
            for (int i = 0; i < lienzos.Length; i++) { lienzos[i].renderMode = RenderMode.ScreenSpaceOverlay; lienzos[i].worldCamera = camaras[i]; lienzos[i].planeDistance = distancias[i]; }
            camara.targetTexture = destinoAnterior; camara.aspect = aspecto; RenderTexture.active = anterior;
            ShaderUtil.allowAsyncCompilation = asincrono;
            Object.Destroy(imagen); Object.Destroy(destino);
        }
    }

    private static void Terminar(Exception error)
    {
        SessionState.SetBool(Clave, false);
        EditorApplication.update -= Revisar;
        Application.logMessageReceived -= Registrar;
        foreach (InputDevice dispositivo in new InputDevice[] { teclado, mando, raton }) if (dispositivo != null && dispositivo.added) InputSystem.RemoveDevice(dispositivo);
        if (ajustesOriginales != null) { var temporal = InputSystem.settings; InputSystem.settings = ajustesOriginales; Object.Destroy(temporal); }
        if (error != null) resultados.Add("FAIL " + error);
        resultados.AddRange(errores);
        Directory.CreateDirectory("Documentation");
        File.WriteAllLines("Documentation/ValidacionModulo18.txt", resultados);
        Time.timeScale = 1;
        EditorApplication.Exit(error == null ? 0 : 1);
    }
}
