using UnityEngine;

// Coleccionable que le suma vida al jugador.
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
