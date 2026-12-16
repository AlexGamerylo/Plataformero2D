using UnityEngine;

/// <summary>Coleccionable que le suma vida al jugador, sin pasar del máximo.</summary>
public class Corazon : MonoBehaviour
{
    public int vidaQueCura = 1;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player")) return;

        GameManager.Instance.SumarVida(vidaQueCura);
        Destroy(gameObject);
    }
}
