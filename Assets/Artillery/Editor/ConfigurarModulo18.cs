using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Amplía la escena guardada, conservando el escenario y las etiquetas del usuario.</summary>
public static class ConfigurarModulo18
{
    public const string Inicio = "Assets/Artillery/Scenes/Inicio.unity";
    public const string Entradas = "Assets/Artillery/Input/ArtilleryControls.inputactions";
    private static readonly Color Azul = Hex("29384E"), Turquesa = Hex("438D91"), Beige = Hex("F8EEDB");
    private static Font Fuente => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    [MenuItem("Artillery/Preparar módulo 18")]
    public static void Preparar()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        InputActionAsset controles = CrearEntradas();
        ConfigurarPrefabCanon(controles);
        var escena = EditorSceneManager.OpenScene(CrearModulo15.Escena);
        Borrar("게임 안내");
        Borrar("게임 흐름");
        Borrar("입력 이벤트");
        var partida = new GameObject("게임 흐름").AddComponent<PartidaArtillery>();
        var canon = Object.FindFirstObjectByType<ControlCanon>();
        CrearSistemaEventos();
        Canvas canvas = CrearCanvas("게임 안내");
        Texto(canvas.transform, "제목", "ARTILLERY", new Vector2(40, -27), new Vector2(650, 65), 46, new Vector2(0, 1), true);
        Text estado = Texto(canvas.transform, "목표 안내", "Alcanza la fortaleza antes de agotar los 5 disparos", new Vector2(42, -99), new Vector2(850, 38), 23, new Vector2(0, 1));
        Texto(canvas.transform, "각도 설명", "ÁNGULO", new Vector2(-42, -27), new Vector2(180, 26), 16, new Vector2(1, 1));
        Text angulo = Texto(canvas.transform, "각도 표시", "20°", new Vector2(-42, -54), new Vector2(180, 52), 38, new Vector2(1, 1), true);
        Texto(canvas.transform, "포탄 설명", "DISPAROS", new Vector2(-250, -27), new Vector2(180, 26), 16, new Vector2(1, 1));
        Text disparos = Texto(canvas.transform, "남은 포탄", "5 / 5", new Vector2(-250, -54), new Vector2(180, 52), 38, new Vector2(1, 1), true);
        Button pausa = Boton(canvas.transform, "일시 정지 버튼", "PAUSA", new Vector2(-42, -132), new Vector2(180, 48), new Vector2(1, 1));
        UnityEventTools.AddPersistentListener(pausa.onClick, partida.Pausar);
        RectTransform pie = Panel(canvas.transform, "조작 안내", new Vector2(0, 24), new Vector2(1430, 90), new Vector2(.5f, 0), Beige);
        Texto(pie, "조작 설명", "A / D · ángulo    |    W / S · fuerza    |    Espacio o clic derecho · disparar    |    Esc · pausa\nMando: stick izquierdo · ángulo    |    stick derecho · fuerza    |    X / A · disparar    |    Start · pausa", Vector2.zero, new Vector2(1390, 75), 19, new Vector2(.5f, .5f));

        GameObject panelPausa = CapaModal(canvas.transform, "일시 정지 화면");
        RectTransform tarjetaPausa = Panel(panelPausa.transform, "일시 정지 카드", Vector2.zero, new Vector2(570, 470), new Vector2(.5f, .5f), Beige);
        Texto(tarjetaPausa, "제목", "PAUSA", new Vector2(0, 165), new Vector2(510, 55), 38, new Vector2(.5f, .5f), true);
        Texto(tarjetaPausa, "설명", "Tu disparo puede esperar.", new Vector2(0, 113), new Vector2(510, 40), 23, new Vector2(.5f, .5f));
        Button continuar = Boton(tarjetaPausa, "계속 버튼", "CONTINUAR", new Vector2(0, 38), new Vector2(410, 60));
        Button repetirPausa = Boton(tarjetaPausa, "다시 시작 버튼", "REINTENTAR", new Vector2(0, -42), new Vector2(410, 60));
        Button inicioPausa = Boton(tarjetaPausa, "처음 화면 버튼", "MENÚ PRINCIPAL", new Vector2(0, -122), new Vector2(410, 60));
        UnityEventTools.AddPersistentListener(continuar.onClick, partida.Continuar);
        UnityEventTools.AddPersistentListener(repetirPausa.onClick, partida.Reintentar);
        UnityEventTools.AddPersistentListener(inicioPausa.onClick, partida.VolverAlInicio);
        Navegacion(continuar, repetirPausa, inicioPausa);
        panelPausa.SetActive(false);

        GameObject panelResultado = CapaModal(canvas.transform, "결과 화면");
        RectTransform tarjetaResultado = Panel(panelResultado.transform, "결과 카드", Vector2.zero, new Vector2(700, 420), new Vector2(.5f, .5f), Beige);
        Text titulo = Texto(tarjetaResultado, "결과 제목", "¡FORTALEZA ALCANZADA!", new Vector2(0, 130), new Vector2(660, 65), 34, new Vector2(.5f, .5f), true);
        Text detalle = Texto(tarjetaResultado, "결과 설명", "Buen disparo. La fortaleza es tuya.", new Vector2(0, 62), new Vector2(640, 65), 24, new Vector2(.5f, .5f));
        Button repetir = Boton(tarjetaResultado, "다시 시작 버튼", "VOLVER A JUGAR", new Vector2(0, -30), new Vector2(440, 62));
        Button inicioResultado = Boton(tarjetaResultado, "처음 화면 버튼", "MENÚ PRINCIPAL", new Vector2(0, -113), new Vector2(440, 62));
        UnityEventTools.AddPersistentListener(repetir.onClick, partida.Reintentar);
        UnityEventTools.AddPersistentListener(inicioResultado.onClick, partida.VolverAlInicio);
        Navegacion(repetir, inicioResultado);
        panelResultado.SetActive(false);

        var datos = new SerializedObject(partida);
        Asignar(datos, "panelPausa", panelPausa); Asignar(datos, "panelResultado", panelResultado);
        Asignar(datos, "tituloResultado", titulo); Asignar(datos, "detalleResultado", detalle);
        Asignar(datos, "textoEstado", estado); Asignar(datos, "botonContinuar", continuar);
        Asignar(datos, "botonReintentar", repetir); Asignar(datos, "botonPausa", pausa);
        datos.ApplyModifiedPropertiesWithoutUndo();
        var objetivo = GameObject.Find("성채").GetComponent<ObjetivoFortaleza>();
        if (objetivo == null) objetivo = GameObject.Find("성채").AddComponent<ObjetivoFortaleza>();
        datos = new SerializedObject(objetivo);
        Asignar(datos, "partida", partida);
        datos.ApplyModifiedPropertiesWithoutUndo();
        datos = new SerializedObject(canon);
        Asignar(datos, "textoAngulo", angulo); Asignar(datos, "textoDisparos", disparos); Asignar(datos, "partida", partida);
        datos.ApplyModifiedPropertiesWithoutUndo();
        canon.GetComponentInChildren<Canvas>().worldCamera = Camera.main;
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        CrearInicio();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Inicio, true), new EditorBuildSettingsScene(CrearModulo15.Escena, true) };
        EditorSceneManager.OpenScene(Inicio);
        AssetDatabase.SaveAssets();
        Debug.Log("Módulo 18 preparado: Input System, fuerza, inicio, pausa y resultados.");
    }

    private static InputActionAsset CrearEntradas()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Artillery/Input")) AssetDatabase.CreateFolder("Assets/Artillery", "Input");
        if (File.Exists(Entradas)) return AssetDatabase.LoadAssetAtPath<InputActionAsset>(Entradas);
        var asset = ScriptableObject.CreateInstance<InputActionAsset>();
        asset.name = "ArtilleryControls";
        var canon = asset.AddActionMap("Canon");
        var apuntar = canon.AddAction("Apuntar", InputActionType.Value, expectedControlLayout: "Axis");
        Eje(apuntar, "<Keyboard>/a", "<Keyboard>/d");
        Eje(apuntar, "<Keyboard>/leftArrow", "<Keyboard>/rightArrow");
        apuntar.AddBinding("<Gamepad>/leftStick/x");
        var fuerza = canon.AddAction("ModificarFuerza", InputActionType.Value, expectedControlLayout: "Axis");
        Eje(fuerza, "<Keyboard>/s", "<Keyboard>/w");
        Eje(fuerza, "<Keyboard>/downArrow", "<Keyboard>/upArrow");
        fuerza.AddBinding("<Gamepad>/rightStick/y");
        canon.AddAction("Cursor", InputActionType.Value, "<Pointer>/position", expectedControlLayout: "Vector2");
        canon.AddAction("ApuntarConRaton", InputActionType.Button, "<Mouse>/leftButton");
        var disparar = canon.AddAction("Disparar", InputActionType.Button, "<Keyboard>/space");
        disparar.AddBinding("<Mouse>/rightButton");
        disparar.AddBinding("<Gamepad>/buttonSouth");
        var global = asset.AddActionMap("Global");
        var pausa = global.AddAction("Pausar", InputActionType.Button, "<Keyboard>/escape");
        pausa.AddBinding("<Gamepad>/start");
        File.WriteAllText(Entradas, asset.ToJson());
        Object.DestroyImmediate(asset);
        AssetDatabase.ImportAsset(Entradas, ImportAssetOptions.ForceSynchronousImport);
        return AssetDatabase.LoadAssetAtPath<InputActionAsset>(Entradas);
    }

    private static void Eje(InputAction accion, string negativo, string positivo) => accion.AddCompositeBinding("1DAxis").With("Negative", negativo).With("Positive", positivo);

    private static void ConfigurarPrefabCanon(InputActionAsset controles)
    {
        const string ruta = "Assets/Artillery/Prefabs/Canon.prefab";
        GameObject raiz = PrefabUtility.LoadPrefabContents(ruta);
        try
        {
            Transform anterior = raiz.transform.Find("발사 힘");
            if (anterior != null) Object.DestroyImmediate(anterior.gameObject);
            var ui = new GameObject("발사 힘", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            ui.transform.SetParent(raiz.transform, false);
            var rect = ui.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(260, 92);
            rect.localScale = Vector3.one * .018f;
            rect.localPosition = new Vector3(.9f, 5.3f, -2);
            Canvas canvas = ui.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 2;
            Panel(rect, "바탕", Vector2.zero, rect.sizeDelta, new Vector2(.5f, .5f), Beige);
            Text texto = Texto(rect, "힘 표시", "FUERZA  22.0", new Vector2(0, 24), new Vector2(240, 30), 22, new Vector2(.5f, .5f), true);
            RectTransform pista = Panel(rect, "힘 조절 막대", new Vector2(0, -16), new Vector2(216, 16), new Vector2(.5f, .5f), Hex("D4D7CF"));
            Slider slider = pista.gameObject.AddComponent<Slider>();
            RectTransform relleno = Panel(pista, "채움", Vector2.zero, Vector2.zero, new Vector2(.5f, .5f), Turquesa);
            Estirar(relleno);
            RectTransform asa = Panel(pista, "손잡이", Vector2.zero, new Vector2(22, 30), new Vector2(.5f, .5f), Azul);
            slider.fillRect = relleno;
            slider.handleRect = asa;
            slider.targetGraphic = asa.GetComponent<Image>();
            slider.minValue = 12; slider.maxValue = 30; slider.value = 22;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            var datos = new SerializedObject(raiz.GetComponent<ControlCanon>());
            Asignar(datos, "controles", controles); Asignar(datos, "sliderFuerza", slider); Asignar(datos, "textoFuerza", texto);
            datos.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(raiz, ruta);
        }
        finally { PrefabUtility.UnloadPrefabContents(raiz); }
    }

    private static void CrearInicio()
    {
        if (File.Exists(Inicio))
        {
            File.Copy(CrearModulo15.Escena, Inicio, true);
            AssetDatabase.ImportAsset(Inicio, ImportAssetOptions.ForceSynchronousImport);
        }
        else AssetDatabase.CopyAsset(CrearModulo15.Escena, Inicio);
        var escena = EditorSceneManager.OpenScene(Inicio);
        Borrar("게임 안내"); Borrar("게임 흐름");
        var canon = Object.FindFirstObjectByType<ControlCanon>();
        canon.enabled = false;
        canon.GetComponentInChildren<Canvas>().gameObject.SetActive(false);
        Object.DestroyImmediate(Object.FindFirstObjectByType<ObjetivoFortaleza>());
        var menu = new GameObject("처음 화면 관리").AddComponent<MenuArtillery>();
        Canvas canvas = CrearCanvas("처음 화면");
        RectTransform principal = Panel(canvas.transform, "시작 카드", new Vector2(75, 25), new Vector2(610, 690), new Vector2(0, .5f), Beige);
        Texto(principal, "단원", "ARTILLERY", new Vector2(0, 270), new Vector2(545, 35), 20, new Vector2(.5f, .5f), true);
        Texto(principal, "제목", "Cada disparo\ncuenta.", new Vector2(0, 163), new Vector2(520, 160), 58, new Vector2(.5f, .5f), true);
        Texto(principal, "설명", "Encuentra el ángulo y la fuerza.\nAlcanza la fortaleza con 5 disparos.", new Vector2(0, 35), new Vector2(520, 80), 25, new Vector2(.5f, .5f));
        Button jugar = Boton(principal, "시작 버튼", "JUGAR", new Vector2(0, -65), new Vector2(450, 66));
        Button controles = Boton(principal, "조작 방법 버튼", "CÓMO JUGAR", new Vector2(0, -151), new Vector2(450, 66));
        Button salir = Boton(principal, "종료 버튼", "SALIR", new Vector2(0, -237), new Vector2(450, 66));
        UnityEventTools.AddPersistentListener(jugar.onClick, menu.Jugar);
        UnityEventTools.AddPersistentListener(controles.onClick, menu.MostrarControles);
        UnityEventTools.AddPersistentListener(salir.onClick, menu.Salir);
        Navegacion(jugar, controles, salir);
        var ayuda = CapaModal(canvas.transform, "조작 방법 화면");
        RectTransform tarjeta = Panel(ayuda.transform, "조작 방법 카드", Vector2.zero, new Vector2(960, 690), new Vector2(.5f, .5f), Beige);
        Texto(tarjeta, "제목", "CÓMO JUGAR", new Vector2(0, 270), new Vector2(880, 60), 40, new Vector2(.5f, .5f), true);
        Texto(tarjeta, "목표", "Un impacto en la fortaleza te da la victoria.\nEspera a que termine cada disparo. Los obstáculos bloquean la bala.", new Vector2(0, 175), new Vector2(880, 90), 23, new Vector2(.5f, .5f));
        Texto(tarjeta, "키보드와 마우스", "TECLADO Y RATÓN\nA / D o flechas izquierda / derecha: ángulo\nW / S o flechas arriba / abajo: fuerza\nEspacio o clic derecho: disparar\nMantener clic izquierdo: apuntar al cursor\nArrastrar la barra: ajustar fuerza  ·  Esc: pausa", new Vector2(-220, -15), new Vector2(430, 285), 22, new Vector2(.5f, .5f));
        Texto(tarjeta, "게임패드", "MANDO\nStick izquierdo: ángulo\nStick derecho: fuerza\nX (PlayStation) / A (Xbox): disparar\nStart / Options: pausa\nCruceta o stick: navegar menús\nX / A: confirmar", new Vector2(220, -15), new Vector2(430, 285), 22, new Vector2(.5f, .5f));
        Button volver = Boton(tarjeta, "돌아가기 버튼", "VOLVER", new Vector2(0, -250), new Vector2(410, 62));
        UnityEventTools.AddPersistentListener(volver.onClick, menu.MostrarPrincipal);
        ayuda.SetActive(false);
        var datos = new SerializedObject(menu);
        Asignar(datos, "panelPrincipal", principal.gameObject); Asignar(datos, "panelControles", ayuda);
        Asignar(datos, "botonJugar", jugar); Asignar(datos, "botonVolver", volver);
        datos.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(escena);
    }

    private static void CrearSistemaEventos()
    {
        var objeto = new GameObject("입력 이벤트", typeof(EventSystem), typeof(InputSystemUIInputModule));
        objeto.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    private static Canvas CrearCanvas(string nombre)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = objeto.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler escala = objeto.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = .5f;
        return canvas;
    }

    private static GameObject CapaModal(Transform padre, string nombre)
    {
        RectTransform rect = Panel(padre, nombre, Vector2.zero, Vector2.zero, new Vector2(.5f, .5f), new Color(.12f, .18f, .23f, .38f));
        Estirar(rect);
        return rect.gameObject;
    }

    private static void Estirar(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static RectTransform Panel(Transform padre, string nombre, Vector2 posicion, Vector2 tamano, Vector2 ancla, Color color)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        var rect = objeto.GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = ancla;
        rect.anchoredPosition = posicion; rect.sizeDelta = tamano;
        Image imagen = objeto.GetComponent<Image>();
        imagen.color = color;
        imagen.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        imagen.type = Image.Type.Sliced;
        return rect;
    }

    private static Text Texto(Transform padre, string nombre, string contenido, Vector2 posicion, Vector2 tamano, int fuente, Vector2 ancla, bool negrita = false)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        var rect = objeto.GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = ancla;
        rect.anchoredPosition = posicion; rect.sizeDelta = tamano;
        Text texto = objeto.GetComponent<Text>();
        texto.font = Fuente; texto.fontSize = fuente; texto.color = Azul;
        texto.fontStyle = negrita ? FontStyle.Bold : FontStyle.Normal;
        texto.text = contenido;
        texto.raycastTarget = false;
        texto.alignment = ancla == new Vector2(0, 1) ? TextAnchor.UpperLeft : ancla == Vector2.one ? TextAnchor.UpperRight : TextAnchor.MiddleCenter;
        return texto;
    }

    private static Button Boton(Transform padre, string nombre, string texto, Vector2 posicion, Vector2 tamano, Vector2? ancla = null)
    {
        RectTransform rect = Panel(padre, nombre, posicion, tamano, ancla ?? new Vector2(.5f, .5f), Color.white);
        Button boton = rect.gameObject.AddComponent<Button>();
        ColorBlock colores = boton.colors;
        colores.normalColor = Turquesa; colores.highlightedColor = Hex("67ACAC"); colores.selectedColor = Hex("327779"); colores.pressedColor = Hex("285D65"); colores.disabledColor = Hex("A0B1AA");
        boton.colors = colores;
        Text etiqueta = Texto(rect, "글자", texto, Vector2.zero, tamano, 23, new Vector2(.5f, .5f), true);
        etiqueta.color = Beige;
        Estirar(etiqueta.rectTransform);
        return boton;
    }

    private static void Navegacion(params Button[] botones)
    {
        for (int i = 0; i < botones.Length; i++)
            botones[i].navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = botones[(i + botones.Length - 1) % botones.Length], selectOnDown = botones[(i + 1) % botones.Length] };
    }

    private static void Asignar(SerializedObject objeto, string campo, Object valor) => objeto.FindProperty(campo).objectReferenceValue = valor;
    private static void Borrar(string nombre) { var objeto = GameObject.Find(nombre); if (objeto != null) Object.DestroyImmediate(objeto); }
    private static Color Hex(string valor) { ColorUtility.TryParseHtmlString("#" + valor, out Color color); return color; }

    public static void PrepararYProbar() { Preparar(); VerificarModulo18.Probar(); }
}
