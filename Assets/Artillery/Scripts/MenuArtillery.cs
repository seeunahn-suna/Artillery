using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MenuArtillery : MonoBehaviour
{
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelControles;
    [SerializeField] private Button botonJugar;
    [SerializeField] private Button botonVolver;

    private void Start()
    {
        Time.timeScale = 1;
        MostrarPrincipal();
    }

    public void Jugar()
    {
        AdministradorJuego.Instancia?.ComenzarNuevaPartida();
        Time.timeScale = 1;
        SceneManager.LoadScene(PartidaArtillery.EscenaJuego);
    }

    public void MostrarControles()
    {
        panelPrincipal.SetActive(false);
        panelControles.SetActive(true);
        botonVolver.Select();
    }

    public void MostrarPrincipal()
    {
        panelControles.SetActive(false);
        panelPrincipal.SetActive(true);
        botonJugar.Select();
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
