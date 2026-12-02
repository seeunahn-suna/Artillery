using UnityEngine;
using UnityEngine.UI;

/// <summary>Apunta el cañón sobre el plano XY, perpendicular a la cámara lateral.</summary>
public sealed class ControlCanon : MonoBehaviour
{
    [SerializeField] private Transform ejeElevacion;
    [SerializeField] private Transform boca;
    [SerializeField] private Camera camara;
    [SerializeField] private LineRenderer direccion;
    [SerializeField] private Text textoAngulo;
    [SerializeField] private float anguloInicial = 40f;
    [SerializeField] private float anguloMinimo = 10f;
    [SerializeField] private float anguloMaximo = 80f;
    [SerializeField] private float velocidadAngular = 35f;

    public float Angulo { get; private set; }
    public Transform EjeElevacion => ejeElevacion;
    public Transform Boca => boca;

    private void Awake() => EstablecerAngulo(anguloInicial);

    private void Update()
    {
        float movimiento = Input.GetAxisRaw("Horizontal");
        if (movimiento != 0) EstablecerAngulo(Angulo + movimiento * velocidadAngular * Time.deltaTime);

        if (Input.GetMouseButton(0) && camara != null)
        {
            Ray rayo = camara.ScreenPointToRay(Input.mousePosition);
            Plane plano = new Plane(Vector3.forward, ejeElevacion.position);
            if (plano.Raycast(rayo, out float distancia)) ApuntarHacia(rayo.GetPoint(distancia));
        }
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
