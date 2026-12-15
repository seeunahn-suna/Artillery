using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum EstadoArtillery { Jugando, Pausa, Victoria, Derrota }

/// <summary>Ciclo de una partida; la munición sigue perteneciendo al singleton.</summary>
public sealed class PartidaArtillery : MonoBehaviour
{
    public const string EscenaJuego = "Artillery";
    public const string EscenaInicio = "Inicio";
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject panelResultado;
    [SerializeField] private Text tituloResultado;
    [SerializeField] private Text detalleResultado;
    [SerializeField] private Text textoEstado;
    [SerializeField] private Button botonContinuar;
    [SerializeField] private Button botonReintentar;
    [SerializeField] private Button botonPausa;
    private readonly HashSet<ImpactoProyectil> proyectiles = new HashSet<ImpactoProyectil>();

    public EstadoArtillery Estado { get; private set; } = EstadoArtillery.Jugando;
    public bool PuedeDisparar => Estado == EstadoArtillery.Jugando && proyectiles.Count == 0;
    public int ProyectilesActivos => proyectiles.Count;

    private void Start()
    {
        Time.timeScale = 1;
        panelPausa.SetActive(false);
        panelResultado.SetActive(false);
        NavegacionDeMenu(false);
        Deseleccionar();
    }

    private void LateUpdate()
    {
        if (Estado != EstadoArtillery.Jugando) return;
        proyectiles.RemoveWhere(p => p == null);
        var administrador = AdministradorJuego.Instancia;
        if (administrador != null && administrador.DisparosRestantes == 0 && proyectiles.Count == 0)
        {
            Terminar(false);
            return;
        }
        textoEstado.text = proyectiles.Count > 0 ? "Bala en vuelo…" : "Alcanza la fortaleza antes de agotar los 5 disparos";
    }

    public void Registrar(ImpactoProyectil proyectil) => proyectiles.Add(proyectil);
    public void Liberar(ImpactoProyectil proyectil) => proyectiles.Remove(proyectil);

    public void AlternarPausa()
    {
        if (Estado == EstadoArtillery.Jugando) Pausar();
        else if (Estado == EstadoArtillery.Pausa) Continuar();
    }

    public void Pausar()
    {
        if (Estado != EstadoArtillery.Jugando) return;
        Estado = EstadoArtillery.Pausa;
        Time.timeScale = 0;
        panelPausa.SetActive(true);
        NavegacionDeMenu(true);
        Seleccionar(botonContinuar);
    }

    public void Continuar()
    {
        if (Estado != EstadoArtillery.Pausa) return;
        panelPausa.SetActive(false);
        Estado = EstadoArtillery.Jugando;
        Time.timeScale = 1;
        NavegacionDeMenu(false);
        Deseleccionar();
    }

    public void Ganar()
    {
        if (Estado == EstadoArtillery.Jugando) Terminar(true);
    }

    private void Terminar(bool victoria)
    {
        Estado = victoria ? EstadoArtillery.Victoria : EstadoArtillery.Derrota;
        // Las partículas y el sonido del último impacto terminan detrás del menú.
        Time.timeScale = 1;
        panelPausa.SetActive(false);
        panelResultado.SetActive(true);
        NavegacionDeMenu(true);
        botonPausa.interactable = false;
        tituloResultado.text = victoria ? "¡FORTALEZA ALCANZADA!" : "SIN MUNICIÓN";
        detalleResultado.text = victoria ? "Buen disparo. La fortaleza es tuya." : "Prueba otra combinación de ángulo y fuerza.";
        textoEstado.text = victoria ? "Victoria" : "Fin de la partida";
        Seleccionar(botonReintentar);
    }

    public void Reintentar()
    {
        Time.timeScale = 1;
        AdministradorJuego.Instancia?.ComenzarNuevaPartida();
        SceneManager.LoadScene(EscenaJuego);
    }

    public void VolverAlInicio()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(EscenaInicio);
    }

    private void OnApplicationFocus(bool enfocado)
    {
        if (!enfocado && !Application.isBatchMode) Pausar();
    }

    private static void Seleccionar(Button boton)
    {
        Deseleccionar();
        if (boton != null) boton.Select();
    }

    private static void Deseleccionar()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    private static void NavegacionDeMenu(bool activa)
    {
        // Durante el juego el stick izquierdo solo apunta, incluso si se ha pulsado el Slider.
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = activa;
    }

    private void OnDestroy() => Time.timeScale = 1;
}
