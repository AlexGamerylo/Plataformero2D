using UnityEngine;

/// <summary>Quita una vida y suena un choque al tocar un objeto con la etiqueta Obstacle.</summary>
public class PlayerCollision : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip crashSound;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            audioSource.PlayOneShot(crashSound);
            GameManager.Instance.PerderVida(1); // al llegar a 0 llama a GameOver()
        }
    }
}
