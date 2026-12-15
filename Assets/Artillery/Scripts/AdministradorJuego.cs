using UnityEngine;

/// <summary>Única instancia que conserva los disparos consumidos durante la sesión.</summary>
public sealed class AdministradorJuego : MonoBehaviour
{
    public static AdministradorJuego Instancia { get; private set; }

    [SerializeField, Min(0)] private int disparosPorJuego = 5;
    private int disparosRealizados;

    public int DisparosPorJuego
    {
        get => disparosPorJuego;
        set => disparosPorJuego = Mathf.Max(0, value);
    }

    public int DisparosRealizados => disparosRealizados;
    public int DisparosRestantes => Mathf.Max(0, DisparosPorJuego - DisparosRealizados);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimpiarReferencia() => Instancia = null;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool IntentarConsumirDisparo()
    {
        if (DisparosRealizados >= DisparosPorJuego) return false;
        disparosRealizados++;
        return true;
    }

    // Se llama desde Jugar/Reintentar, nunca por una simple recarga de escena.
    public void ComenzarNuevaPartida() => disparosRealizados = 0;

    private void OnValidate() => disparosPorJuego = Mathf.Max(0, disparosPorJuego);

    private void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
