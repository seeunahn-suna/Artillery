using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Construye y guarda los assets de la actividad; la escena no depende de este generador al jugar.</summary>
public static class CrearModulo15
{
    public const string Escena = "Assets/Artillery/Scenes/Artillery.unity";
    private const string Raiz = "Assets/Artillery/";
    private static Material arena, borde, madera, maderaClara, metal, piedra, piedraClara, turquesa, cielo, nube, lejania;

    [MenuItem("Artillery/Crear escena del módulo 15")]
    public static void Crear()
    {
        Carpetas();
        arena = Material("Arena", "DDBD91");
        borde = Material("Crema", "F3E6CB");
        madera = Material("Madera", "AD7953");
        maderaClara = Material("MaderaClara", "CCA577");
        metal = Material("MetalAzul", "334B5F", .45f);
        piedra = Material("PiedraAzul", "8EAFB9");
        piedraClara = Material("PiedraClara", "BDD2D4");
        turquesa = Material("Turquesa", "409B9C");
        cielo = Material("ColinaCercana", "AECAC1", 0, true);
        nube = Material("Nubes", "EEF5EF", 0, true);
        lejania = Material("ColinaLejana", "BED7D2", 0, true);

        GameObject canon = CrearCanon();
        GameObject maderaPrefab = CrearBarrera();
        GameObject piedraPrefab = CrearObstaculo();
        GameObject fortaleza = CrearFortaleza();

        var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        PlayerSettings.productName = "Artillery";
        PlayerSettings.companyName = "Seeunahn Suna";
        PlayerSettings.defaultScreenWidth = 1600;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.runInBackground = false;
        PlayerSettings.colorSpace = ColorSpace.Linear;
        QualitySettings.vSyncCount = 1;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ColorHex("BFCED1");
        RenderSettings.fog = false;

        var iluminacion = new GameObject("방향 조명", typeof(Light));
        iluminacion.transform.rotation = Quaternion.Euler(42, -28, 0);
        var luz = iluminacion.GetComponent<Light>();
        luz.type = LightType.Directional;
        luz.intensity = 1.25f;
        luz.color = ColorHex("FFF2DB");
        luz.shadows = LightShadows.Soft;
        luz.shadowStrength = .55f;
        iluminacion.AddComponent<UniversalAdditionalLightData>();

        var camaraObjeto = new GameObject("메인 카메라", typeof(Camera), typeof(AudioListener));
        camaraObjeto.tag = "MainCamera";
        camaraObjeto.transform.position = new Vector3(0, 8.8f, -45);
        Camera camara = camaraObjeto.GetComponent<Camera>();
        camara.orthographic = true;
        camara.orthographicSize = 12;
        camara.nearClipPlane = .1f;
        camara.farClipPlane = 100;
        camara.clearFlags = CameraClearFlags.SolidColor;
        camara.backgroundColor = ColorHex("CBE5E8");
        camara.allowHDR = true;
        camaraObjeto.AddComponent<UniversalAdditionalCameraData>();

        var terreno = new GameObject("지면");
        Caja("모래 지면", terreno.transform, new Vector3(0, -1.6f, 0), new Vector3(56, 3, 5), arena);
        Caja("지면 윗면", terreno.transform, new Vector3(0, -.12f, 0), new Vector3(56, .24f, 5.2f), borde);
        var fondo = new GameObject("배경");
        Colina("먼 언덕", fondo.transform, 8, new[] { -1f, 2, 3.8f, 2.5f, 5.5f, 3.5f, 2, 4, -1 }, lejania);
        Colina("가까운 언덕", fondo.transform, 6, new[] { -1f, .5f, 2, 1, 3.3f, 1.5f, 3, 1, -1 }, cielo);
        CrearNube(fondo.transform, new Vector3(-14, 13, 10), 1.1f);
        CrearNube(fondo.transform, new Vector3(7, 15.2f, 10), 1.3f);
        CrearNube(fondo.transform, new Vector3(19, 11.7f, 10), .8f);

        var jugador = Instancia(canon, "대포", new Vector3(-17.8f, 0, 0));
        var obstaculos = new GameObject("장애물");
        Instancia(maderaPrefab, "나무 방벽", new Vector3(-6, 0, .2f)).transform.SetParent(obstaculos.transform);
        Instancia(piedraPrefab, "돌 장애물", new Vector3(4.5f, 0, .2f)).transform.SetParent(obstaculos.transform);
        Instancia(fortaleza, "성채", new Vector3(16, 0, .3f));
        var adornos = new GameObject("바닥 장식");
        for (int i = 0; i < 9; i++)
        {
            float x = -23 + i * 5.2f;
            var roca = Primitiva("작은 돌", PrimitiveType.Sphere, adornos.transform,
                new Vector3(x, .14f, -.6f), new Vector3(.45f + i % 3 * .1f, .28f, .4f), piedraClara, false);
            roca.transform.Rotate(0, i * 25, 10);
        }
        Text angulo = CrearInterfaz();
        var datos = new SerializedObject(jugador.GetComponent<ControlCanon>());
        datos.FindProperty("camara").objectReferenceValue = camara;
        datos.FindProperty("textoAngulo").objectReferenceValue = angulo;
        datos.ApplyModifiedPropertiesWithoutUndo();
        jugador.GetComponent<ControlCanon>().EstablecerAngulo(40);

        EditorSceneManager.SaveScene(escena, Escena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Escena, true) };
        AssetDatabase.SaveAssets();
        SceneView.lastActiveSceneView?.Frame(new Bounds(new Vector3(0, 3, 0), new Vector3(43, 13, 5)), true);
        Debug.Log("Módulo 15 creado: URP, cañón orientable, dos obstáculos y fortaleza.");
    }

    private static void Carpetas()
    {
        foreach (string carpeta in new[] { "Materials", "Meshes", "Prefabs", "Scenes" })
            if (!AssetDatabase.IsValidFolder(Raiz + carpeta)) AssetDatabase.CreateFolder(Raiz.TrimEnd('/'), carpeta);
    }

    private static Material Material(string nombre, string hex, float metalico = 0, bool plano = false)
    {
        string ruta = Raiz + "Materials/" + nombre + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(Shader.Find(plano ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, ruta);
        }
        material.SetColor("_BaseColor", ColorHex(hex));
        if (!plano) { material.SetFloat("_Metallic", metalico); material.SetFloat("_Smoothness", .25f); }
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Color ColorHex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color color);
        return color;
    }

    private static GameObject CrearCanon()
    {
        var raiz = new GameObject("대포", typeof(ControlCanon));
        Primitiva("원형 받침", PrimitiveType.Cylinder, raiz.transform, new Vector3(0, .18f, 0), new Vector3(1.1f, .18f, .8f), maderaClara);
        Primitiva("받침 테두리", PrimitiveType.Cylinder, raiz.transform, new Vector3(0, .38f, 0), new Vector3(1, .06f, .72f), borde);
        for (int i = -1; i <= 1; i += 2)
        {
            Caja("지지대", raiz.transform, new Vector3(0, 1.05f, i * .57f), new Vector3(.78f, 1.45f, .2f), maderaClara);
            Caja("지지대 장식", raiz.transform, new Vector3(0, 1.05f, i * .69f), new Vector3(.58f, 1.25f, .04f), borde);
        }
        var eje = new GameObject("포신 회전축").transform;
        eje.SetParent(raiz.transform, false);
        eje.localPosition = new Vector3(0, 1.5f, 0);
        var tubo = new GameObject("포신", typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
        tubo.transform.SetParent(eje, false);
        tubo.transform.localPosition = new Vector3(-.45f, 0, 0);
        tubo.GetComponent<MeshFilter>().sharedMesh = Tubo("TuboCanon", 2.8f, .34f, .235f);
        tubo.GetComponent<MeshRenderer>().sharedMaterial = metal;
        tubo.GetComponent<BoxCollider>().center = new Vector3(1.4f, 0, 0);
        tubo.GetComponent<BoxCollider>().size = new Vector3(2.8f, .68f, .68f);
        Primitiva("포신 뒤덮개", PrimitiveType.Sphere, eje, new Vector3(-.42f, 0, 0), Vector3.one * .66f, metal);
        foreach (float x in new[] { -.38f, 2.22f })
        {
            var aro = new GameObject("포신 테두리", typeof(MeshFilter), typeof(MeshRenderer));
            aro.transform.SetParent(eje, false);
            aro.transform.localPosition = new Vector3(x, 0, 0);
            aro.GetComponent<MeshFilter>().sharedMesh = Tubo("AroCanon", .12f, .38f, .235f);
            aro.GetComponent<MeshRenderer>().sharedMaterial = borde;
        }
        var boca = new GameObject("포구").transform;
        boca.SetParent(eje, false);
        boca.localPosition = new Vector3(2.35f, 0, 0);
        var perno = Primitiva("회전축 나사", PrimitiveType.Cylinder, raiz.transform, new Vector3(0, 1.5f, -.77f),
            new Vector3(.22f, .13f, .22f), metal);
        perno.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var guia = new GameObject("조준 방향", typeof(LineRenderer)).GetComponent<LineRenderer>();
        guia.transform.SetParent(raiz.transform, false);
        guia.positionCount = 2;
        guia.useWorldSpace = true;
        guia.startWidth = .055f;
        guia.endWidth = .015f;
        guia.numCapVertices = 5;
        guia.sharedMaterial = Material("GuiaApuntado", "409B9C", 0, true);
        guia.shadowCastingMode = ShadowCastingMode.Off;
        var datos = new SerializedObject(raiz.GetComponent<ControlCanon>());
        datos.FindProperty("ejeElevacion").objectReferenceValue = eje;
        datos.FindProperty("boca").objectReferenceValue = boca;
        datos.FindProperty("direccion").objectReferenceValue = guia;
        datos.ApplyModifiedPropertiesWithoutUndo();
        raiz.GetComponent<ControlCanon>().EstablecerAngulo(40);
        return Guardar(raiz, "Canon");
    }

    private static GameObject CrearBarrera()
    {
        var raiz = new GameObject("나무 방벽");
        for (int i = -1; i <= 1; i += 2)
        {
            Caja("나무 기둥", raiz.transform, new Vector3(i * 1.1f, 1.7f, 0), new Vector3(.3f, 3.4f, .6f), madera);
            Caja("금속 띠", raiz.transform, new Vector3(i * 1.1f, .55f, -.05f), new Vector3(.36f, .22f, .68f), metal);
        }
        for (int i = 0; i < 4; i++)
            Caja("가로 판자", raiz.transform, new Vector3(0, .55f + i * .76f, -.26f), new Vector3(2.8f, .56f, .28f), maderaClara);
        return Guardar(raiz, "BarreraMadera");
    }

    private static GameObject CrearObstaculo()
    {
        var raiz = new GameObject("돌 장애물");
        for (int fila = 0; fila < 6; fila++)
        {
            int cantidad = fila < 3 ? 3 : 2;
            for (int i = 0; i < cantidad; i++)
                Caja("돌 블록", raiz.transform, new Vector3((i - (cantidad - 1) * .5f) * .91f, .4f + fila * .8f, 0),
                    new Vector3(.88f, .77f, 1.1f), (fila + i) % 2 == 0 ? piedra : piedraClara);
        }
        Caja("덮개 돌", raiz.transform, new Vector3(0, 4.9f, 0), new Vector3(2.15f, .24f, 1.35f), borde);
        return Guardar(raiz, "ObstaculoPiedra");
    }

    private static GameObject CrearFortaleza()
    {
        var raiz = new GameObject("성채");
        for (int fila = 0; fila < 5; fila++)
            for (int columna = 0; columna < 6; columna++)
                Caja("성벽 돌", raiz.transform, new Vector3((columna - 2.5f) * .8f, .4f + fila * .78f, 0),
                    new Vector3(.78f, .75f, 1.6f), (fila + columna) % 3 == 0 ? piedraClara : piedra);
        Caja("성벽 윗장식", raiz.transform, new Vector3(0, 4.04f, 0), new Vector3(5, .25f, 1.9f), borde);
        for (int lado = -1; lado <= 1; lado += 2)
        {
            var torre = new GameObject("망루").transform;
            torre.SetParent(raiz.transform, false);
            torre.localPosition = new Vector3(lado * 2.8f, 0, 0);
            Caja("망루 몸체", torre, new Vector3(0, 3.2f, 0), new Vector3(1.7f, 6.4f, 2.1f), piedra);
            foreach (float y in new[] { .2f, 3.9f, 6.35f })
                Caja("망루 장식띠", torre, new Vector3(0, y, 0), new Vector3(1.85f, .25f, 2.25f), borde);
            for (int i = -1; i <= 1; i++)
                Caja("망루 여장", torre, new Vector3(i * .65f, 6.85f, 0), new Vector3(.47f, .85f, 2.1f), piedraClara);
            Caja("망루 창문", torre, new Vector3(0, 4.9f, -1.07f), new Vector3(.3f, .95f, .06f), metal);
        }
        Caja("성문", raiz.transform, new Vector3(0, 1.38f, -.84f), new Vector3(1.25f, 2.76f, .14f), madera);
        Caja("성문 장식", raiz.transform, new Vector3(0, .8f, -.94f), new Vector3(1.2f, .13f, .05f), metal);
        Caja("깃대", raiz.transform, new Vector3(0, 6.1f, .3f), new Vector3(.09f, 4, .09f), metal);
        Caja("깃발", raiz.transform, new Vector3(.65f, 7.55f, .3f), new Vector3(1.3f, .85f, .08f), turquesa);
        for (int i = -2; i <= 2; i++)
            Caja("성벽 여장", raiz.transform, new Vector3(i * .9f, 4.5f, 0), new Vector3(.55f, .7f, 1.6f), piedraClara);
        return Guardar(raiz, "Fortaleza");
    }

    private static Text CrearInterfaz()
    {
        var objeto = new GameObject("게임 안내", typeof(Canvas), typeof(CanvasScaler));
        objeto.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var escala = objeto.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = .5f;
        Texto("제목", objeto.transform, "ARTILLERY", new Vector2(40, -30), new Vector2(620, 72), 52, TextAnchor.UpperLeft, true);
        Texto("부제", objeto.transform, "Apunta hacia la fortaleza", new Vector2(43, -107), new Vector2(620, 40), 23);
        Text angulo = Texto("각도 표시", objeto.transform, "40°", new Vector2(-40, -48), new Vector2(200, 62), 42, TextAnchor.UpperRight, true);
        angulo.rectTransform.anchorMin = angulo.rectTransform.anchorMax = new Vector2(1, 1);
        angulo.rectTransform.pivot = new Vector2(1, 1);
        Texto("각도 설명", objeto.transform, "ÁNGULO", new Vector2(-40, -24), new Vector2(200, 24), 16, TextAnchor.UpperRight)
            .rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Right, 40, 200);
        var panel = new GameObject("조작 안내", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(objeto.transform, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
        rect.pivot = new Vector2(.5f, 0);
        rect.anchoredPosition = new Vector2(0, 28);
        rect.sizeDelta = new Vector2(1110, 70);
        panel.GetComponent<Image>().color = new Color(.96f, .93f, .85f, .96f);
        panel.GetComponent<Image>().raycastTarget = false;
        Texto("조작 설명", panel.transform,
            "A / D  o  ← / →  para inclinar     ·     Mantén clic izquierdo para apuntar al cursor",
            new Vector2(15, -14), new Vector2(1080, 44), 22, TextAnchor.MiddleCenter);
        return angulo;
    }

    private static Text Texto(string nombre, Transform padre, string contenido, Vector2 posicion, Vector2 tamano,
        int fuente, TextAnchor alineacion = TextAnchor.UpperLeft, bool negrita = false)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        objeto.transform.SetParent(padre, false);
        var texto = objeto.GetComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = fuente;
        texto.fontStyle = negrita ? FontStyle.Bold : FontStyle.Normal;
        texto.color = ColorHex("334B5F");
        texto.alignment = alineacion;
        texto.raycastTarget = false;
        texto.horizontalOverflow = HorizontalWrapMode.Wrap;
        var rect = texto.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;
        return texto;
    }

    private static void CrearNube(Transform padre, Vector3 posicion, float escala)
    {
        var grupo = new GameObject("구름").transform;
        grupo.SetParent(padre, false);
        grupo.localPosition = posicion;
        grupo.localScale = Vector3.one * escala;
        for (int i = 0; i < 4; i++)
            Primitiva("구름 조각", PrimitiveType.Sphere, grupo, new Vector3(i * .85f, i % 2 * .22f, 0),
                new Vector3(1.8f, .7f + i % 2 * .25f, .2f), nube, false);
    }

    private static void Colina(string nombre, Transform padre, float profundidad, float[] alturas, Material material)
    {
        var puntos = new List<Vector3>();
        var triangulos = new List<int>();
        for (int i = 0; i < alturas.Length; i++)
        {
            float x = Mathf.Lerp(-32, 32, (float)i / (alturas.Length - 1));
            puntos.Add(new Vector3(x, -3, profundidad));
            puntos.Add(new Vector3(x, alturas[i], profundidad));
            if (i == 0) continue;
            int a = (i - 1) * 2;
            triangulos.AddRange(new[] { a, a + 1, a + 3, a, a + 3, a + 2 });
        }
        var mesh = new Mesh { name = nombre };
        mesh.SetVertices(puntos);
        mesh.SetTriangles(triangulos, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        string ruta = Raiz + "Meshes/" + nombre + ".asset";
        Mesh guardado = GuardarMalla(mesh, ruta);
        var objeto = new GameObject(nombre, typeof(MeshFilter), typeof(MeshRenderer));
        objeto.transform.SetParent(padre, false);
        objeto.GetComponent<MeshFilter>().sharedMesh = guardado;
        objeto.GetComponent<MeshRenderer>().sharedMaterial = material;
        objeto.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
    }

    private static Mesh Tubo(string nombre, float largo, float radio, float interior)
    {
        const int segmentos = 32;
        var vertices = new List<Vector3>();
        var indices = new List<int>();
        for (int i = 0; i < segmentos; i++)
        {
            float a = i * Mathf.PI * 2 / segmentos;
            float b = (i + 1) * Mathf.PI * 2 / segmentos;
            Vector3 Exterior(float x, float angulo, float r) => new Vector3(x, Mathf.Cos(angulo) * r, Mathf.Sin(angulo) * r);
            Quad(vertices, indices, Exterior(0, a, radio), Exterior(0, b, radio), Exterior(largo, b, radio), Exterior(largo, a, radio));
            Quad(vertices, indices, Exterior(0, b, interior), Exterior(0, a, interior), Exterior(largo, a, interior), Exterior(largo, b, interior));
            Quad(vertices, indices, Exterior(largo, a, radio), Exterior(largo, b, radio), Exterior(largo, b, interior), Exterior(largo, a, interior));
            Quad(vertices, indices, Exterior(0, b, radio), Exterior(0, a, radio), Exterior(0, a, interior), Exterior(0, b, interior));
        }
        var mesh = new Mesh { name = nombre };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(indices, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return GuardarMalla(mesh, Raiz + "Meshes/" + nombre + ".asset");
    }

    private static void Quad(List<Vector3> vertices, List<int> triangulos, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int inicio = vertices.Count;
        vertices.AddRange(new[] { a, b, c, d });
        triangulos.AddRange(new[] { inicio, inicio + 1, inicio + 2, inicio, inicio + 2, inicio + 3 });
    }

    private static Mesh GuardarMalla(Mesh mesh, string ruta)
    {
        var anterior = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
        if (anterior == null) { AssetDatabase.CreateAsset(mesh, ruta); return mesh; }
        EditorUtility.CopySerialized(mesh, anterior);
        Object.DestroyImmediate(mesh);
        return anterior;
    }

    private static GameObject Caja(string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material material) =>
        Primitiva(nombre, PrimitiveType.Cube, padre, posicion, escala, material);

    private static GameObject Primitiva(string nombre, PrimitiveType tipo, Transform padre, Vector3 posicion, Vector3 escala,
        Material material, bool colision = true)
    {
        var objeto = GameObject.CreatePrimitive(tipo);
        objeto.name = nombre;
        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = posicion;
        objeto.transform.localScale = escala;
        objeto.GetComponent<Renderer>().sharedMaterial = material;
        if (!colision)
        {
            Object.DestroyImmediate(objeto.GetComponent<Collider>());
            objeto.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
        return objeto;
    }

    private static GameObject Guardar(GameObject objeto, string nombre)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(objeto, Raiz + "Prefabs/" + nombre + ".prefab");
        Object.DestroyImmediate(objeto);
        return prefab;
    }

    private static GameObject Instancia(GameObject prefab, string nombre, Vector3 posicion)
    {
        var objeto = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        objeto.name = nombre;
        objeto.transform.position = posicion;
        return objeto;
    }
}
