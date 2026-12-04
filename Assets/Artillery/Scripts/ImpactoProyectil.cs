using UnityEngine;

/// <summary>Una única explosión al primer impacto físico; no aplica daño al escenario.</summary>
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public sealed class ImpactoProyectil : MonoBehaviour
{
    [SerializeField] private GameObject prefabExplosion;
    [SerializeField] private TrailRenderer estela;
    private bool detonado;

    private void OnCollisionEnter(Collision colision)
    {
        if (detonado) return;
        detonado = true;
        Vector3 punto = colision.contactCount > 0 ? colision.GetContact(0).point : transform.position;
        // Sitúa el billboard delante de las paredes, manteniendo el suelo como oclusor.
        punto.z = Mathf.Min(punto.z, -1.5f);
        if (prefabExplosion != null)
        {
            GameObject explosion = Instantiate(prefabExplosion, punto, Quaternion.identity);
            explosion.name = "폭발";
            Destroy(explosion, 2.4f);
        }
        if (estela != null)
        {
            estela.transform.SetParent(null, true);
            estela.emitting = false;
            Destroy(estela.gameObject, estela.time + .1f);
        }
        Destroy(gameObject);
    }
}
