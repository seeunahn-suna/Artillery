using UnityEngine;

/// <summary>Un impacto directo en cualquier collider de la fortaleza cumple el objetivo.</summary>
public sealed class ObjetivoFortaleza : MonoBehaviour
{
    [SerializeField] private PartidaArtillery partida;
    private bool alcanzada;

    public void RecibirImpacto()
    {
        if (alcanzada || partida == null || partida.Estado != EstadoArtillery.Jugando) return;
        alcanzada = true;
        partida.Ganar();
        gameObject.SetActive(false);
    }
}
