using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

public static class ConfigurarModulo17
{
    public const string Grafo = "Assets/Artillery/Shaders/BalaEnergetica.shadergraph";
    public const string Textura = "Assets/Artillery/ThirdParty/ExplosionAtlas/explosion_atlas_512x512.png";
    public const string Sonido = "Assets/Artillery/ThirdParty/Audio/cannon_01.ogg";
    public const string Explosion = "Assets/Artillery/Prefabs/Explosion.prefab";

    [MenuItem("Artillery/Preparar módulo 17")]
    public static void Preparar()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ConfigurarImportadores();
        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(Grafo);
        if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("El Shader Graph de la bala no compiló.");
        Material materialBala = GuardarMaterial("BalaEnergetica", shader);
        Material flash = MaterialParticulas("ExplosionAtlas", true);
        Material humo = MaterialParticulas("HumoExplosion", false);
        GameObject explosion = CrearExplosion(flash, humo);
        Material materialEstela = MaterialParticulas("EstelaBala", true, false);
        ConfigurarProyectil(materialBala, materialEstela, explosion);
        ConfigurarAudio();
        var escena = EditorSceneManager.OpenScene(CrearModulo15.Escena);
        ControlCanon canon = Object.FindFirstObjectByType<ControlCanon>();
        var datos = new SerializedObject(canon);
        // Una inclinación inicial baja permite ver un impacto en el escenario con el primer disparo.
        datos.FindProperty("anguloInicial").floatValue = 20;
        datos.ApplyModifiedPropertiesWithoutUndo();
        canon.EstablecerAngulo(20);
        EditorSceneManager.SaveScene(escena);
        AssetDatabase.SaveAssets();
        Debug.Log("Módulo 17 preparado: explosión propia, Shader Graph y AudioSource de disparo.");
    }

    private static void ConfigurarImportadores()
    {
        var textura = (TextureImporter)AssetImporter.GetAtPath(Textura);
        textura.textureType = TextureImporterType.Default;
        textura.alphaIsTransparency = true;
        textura.mipmapEnabled = false;
        textura.wrapMode = TextureWrapMode.Clamp;
        textura.filterMode = FilterMode.Bilinear;
        textura.maxTextureSize = 1024;
        textura.SaveAndReimport();
        var audio = (AudioImporter)AssetImporter.GetAtPath(Sonido);
        audio.forceToMono = true;
        AudioImporterSampleSettings ajustes = audio.defaultSampleSettings;
        ajustes.preloadAudioData = true;
        ajustes.loadType = AudioClipLoadType.DecompressOnLoad;
        ajustes.compressionFormat = AudioCompressionFormat.Vorbis;
        ajustes.quality = .7f;
        audio.defaultSampleSettings = ajustes;
        audio.SaveAndReimport();
    }

    private static Material GuardarMaterial(string nombre, Shader shader)
    {
        string ruta = $"Assets/Artillery/Materials/{nombre}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material == null)
        {
            material = new Material(shader) { name = nombre };
            AssetDatabase.CreateAsset(material, ruta);
        }
        else material.shader = shader;
        return material;
    }

    private static Material MaterialParticulas(string nombre, bool aditivo, bool atlas = true)
    {
        Material material = GuardarMaterial(nombre, Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        if (atlas) material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Textura));
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Surface", 1);
        material.SetFloat("_Blend", aditivo ? 2 : 0);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)(aditivo ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
        material.SetFloat("_ZWrite", 0);
        material.SetFloat("_Cull", (float)CullMode.Off);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = (int)RenderQueue.Transparent;
        material.SetShaderPassEnabled("ShadowCaster", false);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static GameObject CrearExplosion(Material flash, Material humo)
    {
        var raiz = new GameObject("폭발");
        ParticleSystem centro = Particulas(raiz, flash, 1, .5f, 1.7f, 0, new Color(1, .95f, .8f, 1));
        Atlas(centro, true);
        var colorCentro = centro.colorOverLifetime;
        colorCentro.enabled = true;
        colorCentro.color = Gradiente(new Color(1, 1, .85f), new Color(1, .48f, .13f), 1);
        var tamanoCentro = centro.sizeOverLifetime;
        tamanoCentro.enabled = true;
        tamanoCentro.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .35f, 1, 1.2f));

        var chispas = new GameObject("불꽃");
        chispas.transform.SetParent(raiz.transform, false);
        ParticleSystem fuego = Particulas(chispas, flash, 16, .65f, .3f, 4.2f, new Color(1, .7f, .2f));
        Atlas(fuego, false);
        var forma = fuego.shape;
        forma.enabled = true;
        forma.shapeType = ParticleSystemShapeType.Circle;
        forma.radius = .1f;
        var principal = fuego.main;
        principal.startSpeed = new ParticleSystem.MinMaxCurve(2.2f, 4.2f);
        principal.gravityModifier = .2f;
        var desvanecer = fuego.colorOverLifetime;
        desvanecer.enabled = true;
        desvanecer.color = Gradiente(Color.white, new Color(1, .25f, .05f), 1);
        var encoger = fuego.sizeOverLifetime;
        encoger.enabled = true;
        encoger.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));

        var nube = new GameObject("연기");
        nube.transform.SetParent(raiz.transform, false);
        nube.transform.localPosition = new Vector3(0, .2f, .05f);
        ParticleSystem humoPs = Particulas(nube, humo, 6, 1.35f, .85f, .7f, new Color(.28f, .28f, .28f, .5f));
        Atlas(humoPs, false);
        var formaHumo = humoPs.shape;
        formaHumo.enabled = true;
        formaHumo.shapeType = ParticleSystemShapeType.Circle;
        formaHumo.radius = .35f;
        var velocidad = humoPs.velocityOverLifetime;
        velocidad.enabled = true;
        velocidad.space = ParticleSystemSimulationSpace.World;
        velocidad.y = new ParticleSystem.MinMaxCurve(.8f);
        var colorHumo = humoPs.colorOverLifetime;
        colorHumo.enabled = true;
        colorHumo.color = Gradiente(Color.white, new Color(.4f, .4f, .4f), .6f);
        var crecer = humoPs.sizeOverLifetime;
        crecer.enabled = true;
        crecer.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .6f, 1, 1.8f));
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(raiz, Explosion);
        Object.DestroyImmediate(raiz);
        return prefab;
    }

    private static ParticleSystem Particulas(GameObject objeto, Material material, short cantidad, float vida,
        float tamano, float rapidez, Color color)
    {
        var sistema = objeto.AddComponent<ParticleSystem>();
        sistema.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var principal = sistema.main;
        principal.duration = .6f;
        principal.loop = false;
        principal.playOnAwake = true;
        principal.startLifetime = vida;
        principal.startSize = tamano;
        principal.startSpeed = rapidez;
        principal.startColor = color;
        principal.simulationSpace = ParticleSystemSimulationSpace.World;
        principal.maxParticles = 40;
        var emision = sistema.emission;
        emision.rateOverTime = 0;
        emision.SetBursts(new[] { new ParticleSystem.Burst(0, cantidad) });
        var forma = sistema.shape;
        forma.enabled = false;
        var renderer = sistema.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = material;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return sistema;
    }

    private static void Atlas(ParticleSystem sistema, bool animado)
    {
        var atlas = sistema.textureSheetAnimation;
        atlas.enabled = true;
        atlas.numTilesX = 3;
        atlas.numTilesY = 3;
        atlas.animation = ParticleSystemAnimationType.WholeSheet;
        atlas.cycleCount = 1;
        atlas.frameOverTime = animado ? new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 0, 1, 1)) :
            new ParticleSystem.MinMaxCurve(0);
        atlas.startFrame = animado ? new ParticleSystem.MinMaxCurve(0) : new ParticleSystem.MinMaxCurve(0, .88f);
    }

    private static Gradient Gradiente(Color inicio, Color fin, float alfa)
    {
        var gradiente = new Gradient();
        gradiente.SetKeys(new[] { new GradientColorKey(inicio, 0), new GradientColorKey(fin, 1) },
            new[] { new GradientAlphaKey(alfa, 0), new GradientAlphaKey(alfa, .18f), new GradientAlphaKey(0, 1) });
        return gradiente;
    }

    private static void ConfigurarProyectil(Material materialBala, Material materialEstela, GameObject explosion)
    {
        const string ruta = "Assets/Artillery/Prefabs/Proyectil.prefab";
        GameObject objeto = PrefabUtility.LoadPrefabContents(ruta);
        try
        {
            objeto.GetComponent<Renderer>().sharedMaterial = materialBala;
            Transform hijo = objeto.transform.Find("탄도 잔상");
            if (hijo == null) { hijo = new GameObject("탄도 잔상").transform; hijo.SetParent(objeto.transform, false); }
            var estela = hijo.GetComponent<TrailRenderer>();
            if (estela == null) estela = hijo.gameObject.AddComponent<TrailRenderer>();
            estela.sharedMaterial = materialEstela;
            estela.time = .18f;
            estela.minVertexDistance = .05f;
            estela.widthMultiplier = .12f;
            estela.widthCurve = AnimationCurve.Linear(0, 1, 1, 0);
            estela.colorGradient = Gradiente(new Color(1, .8f, .35f), new Color(1, .32f, .07f), .65f);
            estela.shadowCastingMode = ShadowCastingMode.Off;
            var impacto = objeto.GetComponent<ImpactoProyectil>();
            if (impacto == null) impacto = objeto.AddComponent<ImpactoProyectil>();
            var datos = new SerializedObject(impacto);
            datos.FindProperty("prefabExplosion").objectReferenceValue = explosion;
            datos.FindProperty("estela").objectReferenceValue = estela;
            datos.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(objeto, ruta);
        }
        finally { PrefabUtility.UnloadPrefabContents(objeto); }
    }

    private static void ConfigurarAudio()
    {
        const string ruta = "Assets/Artillery/Prefabs/Canon.prefab";
        GameObject objeto = PrefabUtility.LoadPrefabContents(ruta);
        try
        {
            var fuente = objeto.GetComponent<AudioSource>();
            if (fuente == null) fuente = objeto.AddComponent<AudioSource>();
            fuente.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Sonido);
            fuente.playOnAwake = false;
            fuente.loop = false;
            fuente.spatialBlend = 0;
            fuente.volume = .35f;
            var datos = new SerializedObject(objeto.GetComponent<ControlCanon>());
            datos.FindProperty("fuenteDisparo").objectReferenceValue = fuente;
            datos.FindProperty("sonidoDisparo").objectReferenceValue = fuente.clip;
            datos.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(objeto, ruta);
        }
        finally { PrefabUtility.UnloadPrefabContents(objeto); }
    }

    public static void PrepararYProbar()
    {
        Preparar();
        VerificarModulo17.Probar();
    }
}
