using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Añade la actividad del singleton a la escena existente, sin regenerar el escenario.</summary>
public static class ConfigurarModulo16
{
    [MenuItem("Artillery/Preparar módulo 16")]
    public static void Preparar()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        const string rutaProyectil = "Assets/Artillery/Prefabs/Proyectil.prefab";
        var bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bola.name = "포탄";
        bola.transform.localScale = Vector3.one * .36f;
        bola.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Artillery/Materials/MetalAzul.mat");
        var cuerpo = bola.AddComponent<Rigidbody>();
        cuerpo.mass = .5f;
        cuerpo.useGravity = true;
        cuerpo.interpolation = RigidbodyInterpolation.Interpolate;
        cuerpo.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        cuerpo.constraints = RigidbodyConstraints.FreezePositionZ;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(bola, rutaProyectil);
        Object.DestroyImmediate(bola);

        const string rutaCanon = "Assets/Artillery/Prefabs/Canon.prefab";
        GameObject contenido = PrefabUtility.LoadPrefabContents(rutaCanon);
        try
        {
            var datos = new SerializedObject(contenido.GetComponent<ControlCanon>());
            datos.FindProperty("prefabProyectil").objectReferenceValue = prefab.GetComponent<Rigidbody>();
            datos.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(contenido, rutaCanon);
        }
        finally { PrefabUtility.UnloadPrefabContents(contenido); }

        var escena = EditorSceneManager.OpenScene(CrearModulo15.Escena);
        var administrador = Object.FindFirstObjectByType<AdministradorJuego>();
        if (administrador == null) administrador = new GameObject(nameof(AdministradorJuego)).AddComponent<AdministradorJuego>();
        administrador.name = nameof(AdministradorJuego);

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        Text angulo = canvas.GetComponentsInChildren<Text>().First(t => t.name == "각도 표시");
        Text disparos = canvas.GetComponentsInChildren<Text>().FirstOrDefault(t => t.name == "남은 포탄");
        if (disparos == null) disparos = Object.Instantiate(angulo, canvas.transform);
        disparos.name = "남은 포탄";
        disparos.fontSize = 36;
        disparos.text = $"{administrador.DisparosPorJuego} / {administrador.DisparosPorJuego}";
        disparos.rectTransform.anchoredPosition = new Vector2(-260, -48);
        Text etiqueta = canvas.GetComponentsInChildren<Text>().FirstOrDefault(t => t.name == "포탄 설명");
        if (etiqueta == null) etiqueta = Object.Instantiate(disparos, canvas.transform);
        etiqueta.name = "포탄 설명";
        etiqueta.text = "DISPAROS";
        etiqueta.fontSize = 16;
        etiqueta.fontStyle = FontStyle.Normal;
        etiqueta.rectTransform.anchoredPosition = new Vector2(-260, -24);
        etiqueta.rectTransform.sizeDelta = new Vector2(200, 24);

        Text ayuda = canvas.GetComponentsInChildren<Text>().First(t => t.name == "조작 설명");
        ayuda.text = "A / D o ← / → · inclinar    |    Mantén clic izquierdo · apuntar\nEspacio o clic derecho · disparar";
        ayuda.fontSize = 19;
        ayuda.rectTransform.anchoredPosition = new Vector2(15, -10);
        ayuda.rectTransform.sizeDelta = new Vector2(1080, 50);
        var canon = new SerializedObject(Object.FindFirstObjectByType<ControlCanon>());
        canon.FindProperty("textoDisparos").objectReferenceValue = disparos;
        canon.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Debug.Log("Módulo 16 preparado: singleton AdministradorJuego y cinco disparos por sesión.");
    }

    public static void PrepararYProbar()
    {
        Preparar();
        VerificarModulo16.Probar();
    }
}
