using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Apunta el cañón sobre el plano XY, perpendicular a la cámara lateral.</summary>
public sealed class ControlCanon : MonoBehaviour
{
    [SerializeField] private Transform ejeElevacion;
    [SerializeField] private Transform boca;
    [SerializeField] private Camera camara;
    [SerializeField] private LineRenderer direccion;
    [SerializeField] private Text textoAngulo;
    [SerializeField] private Text textoDisparos;
    [SerializeField] private Rigidbody prefabProyectil;
    [SerializeField, Min(.1f)] private float velocidadDisparo = 22f;
    [SerializeField, Min(.1f)] private float vidaProyectil = 8f;
    [SerializeField] private AudioSource fuenteDisparo;
    [SerializeField] private AudioClip sonidoDisparo;
    [SerializeField] private float anguloInicial = 40f;
    [SerializeField] private float anguloMinimo = 10f;
    [SerializeField] private float anguloMaximo = 80f;
    [SerializeField] private float velocidadAngular = 35f;
    [SerializeField] private InputActionAsset controles;
    [SerializeField] private Slider sliderFuerza;
    [SerializeField] private Text textoFuerza;
    [SerializeField] private PartidaArtillery partida;
    [SerializeField] private float fuerzaMinima = 12f;
    [SerializeField] private float fuerzaMaxima = 30f;
    [SerializeField] private float cambioFuerzaPorSegundo = 8f;
    private InputActionAsset entradas;
    private InputActionMap juego;
    private InputAction apuntar, cursor, mantenerApuntado, modificarFuerza;
    private float fuerza;
    private int ultimoTotal = -1;
    private int ultimosRestantes = -1;

    public float Angulo { get; private set; }
    public Transform EjeElevacion => ejeElevacion;
    public Transform Boca => boca;
    public float Fuerza => fuerza;
    public InputActionAsset ControlesActivos => entradas;

    private void Awake()
    {
        EstablecerAngulo(anguloInicial);
        EstablecerFuerza(velocidadDisparo);
        if (sliderFuerza != null) sliderFuerza.onValueChanged.AddListener(EstablecerFuerza);
        if (controles == null) return;
        // Una copia por cañón evita compartir habilitación y callbacks con otros objetos.
        entradas = Instantiate(controles);
        juego = entradas.FindActionMap("Canon", true);
        apuntar = juego.FindAction("Apuntar", true);
        cursor = juego.FindAction("Cursor", true);
        mantenerApuntado = juego.FindAction("ApuntarConRaton", true);
        modificarFuerza = juego.FindAction("ModificarFuerza", true);
        juego.FindAction("Disparar", true).performed += DispararDesdeEntrada;
        entradas.FindAction("Global/Pausar", true).performed += PausarDesdeEntrada;
    }

    private void OnEnable()
    {
        if (entradas != null) entradas.Enable();
    }

    private void OnDisable()
    {
        if (entradas != null) entradas.Disable();
    }

    private void OnDestroy()
    {
        if (sliderFuerza != null) sliderFuerza.onValueChanged.RemoveListener(EstablecerFuerza);
        if (entradas != null) Destroy(entradas);
    }

    private void DispararDesdeEntrada(InputAction.CallbackContext contexto) => IntentarDisparar();
    private void PausarDesdeEntrada(InputAction.CallbackContext contexto) => partida?.AlternarPausa();

    private void Update()
    {
        ActualizarDisparos();
        bool jugando = partida == null || partida.Estado == EstadoArtillery.Jugando;
        if (juego != null && juego.enabled != jugando)
        {
            if (jugando) juego.Enable(); else juego.Disable();
        }
        if (!jugando || juego == null) return;
        float movimiento = apuntar.ReadValue<float>();
        if (movimiento != 0) EstablecerAngulo(Angulo + movimiento * velocidadAngular * Time.deltaTime);

        if (mantenerApuntado.IsPressed() && camara != null &&
            (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
        {
            Ray rayo = camara.ScreenPointToRay(cursor.ReadValue<Vector2>());
            Plane plano = new Plane(Vector3.forward, ejeElevacion.position);
            if (plano.Raycast(rayo, out float distancia)) ApuntarHacia(rayo.GetPoint(distancia));
        }

        float cambio = modificarFuerza.ReadValue<float>();
        if (cambio != 0) EstablecerFuerza(Fuerza + cambio * cambioFuerzaPorSegundo * Time.deltaTime);
    }

    public void EstablecerFuerza(float valor)
    {
        fuerza = Mathf.Clamp(valor, fuerzaMinima, fuerzaMaxima);
        if (sliderFuerza != null) sliderFuerza.SetValueWithoutNotify(fuerza);
        if (textoFuerza != null) textoFuerza.text = $"FUERZA  {fuerza:0.0}";
    }

    public bool IntentarDisparar()
    {
        AdministradorJuego administrador = AdministradorJuego.Instancia;
        if (partida != null && !partida.PuedeDisparar) return false;
        if (administrador == null || prefabProyectil == null || boca == null || ejeElevacion == null) return false;
        // El presupuesto de toda la sesión pertenece al singleton, no a cada cañón.
        if (administrador.DisparosRealizados >= administrador.DisparosPorJuego) return false;
        if (!administrador.IntentarConsumirDisparo()) return false;

        Rigidbody proyectil = Instantiate(prefabProyectil, boca.position + ejeElevacion.right * .25f, Quaternion.identity);
        proyectil.name = "포탄";
        proyectil.velocity = ejeElevacion.right * Fuerza;
        proyectil.GetComponent<ImpactoProyectil>()?.Inicializar(partida);
        Destroy(proyectil.gameObject, vidaProyectil);
        if (fuenteDisparo != null && sonidoDisparo != null) fuenteDisparo.PlayOneShot(sonidoDisparo);
        ActualizarDisparos();
        return true;
    }

    private void ActualizarDisparos()
    {
        AdministradorJuego administrador = AdministradorJuego.Instancia;
        if (textoDisparos == null || administrador == null) return;
        if (ultimoTotal == administrador.DisparosPorJuego && ultimosRestantes == administrador.DisparosRestantes) return;
        ultimoTotal = administrador.DisparosPorJuego;
        ultimosRestantes = administrador.DisparosRestantes;
        textoDisparos.text = $"{ultimosRestantes} / {ultimoTotal}";
    }

    public void ApuntarHacia(Vector3 punto)
    {
        Vector3 vector = punto - ejeElevacion.position;
        if (vector.x > .05f)
            EstablecerAngulo(Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg);
    }

    public void EstablecerAngulo(float grados)
    {
        Angulo = Mathf.Clamp(grados, anguloMinimo, anguloMaximo);
        ejeElevacion.localRotation = Quaternion.AngleAxis(Angulo, Vector3.forward);
        if (textoAngulo != null) textoAngulo.text = $"{Angulo:0}°";
        ActualizarDireccion();
    }

    private void LateUpdate() => ActualizarDireccion();

    private void ActualizarDireccion()
    {
        if (direccion == null || boca == null) return;
        direccion.SetPosition(0, boca.position + ejeElevacion.right * .12f);
        direccion.SetPosition(1, boca.position + ejeElevacion.right * 1.8f);
    }
}
