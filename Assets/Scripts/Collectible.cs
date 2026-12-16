using UnityEngine;

/// <summary>Coleccionable que suma puntos al tocarlo y desaparece.</summary>
public class Collectible : MonoBehaviour
{
    public int points = 10;
    public AudioSource audioSource;
    public AudioClip collectSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(points);

            // Si a esta copia no se le asignó el AudioSource, igual suena
            if (audioSource != null)
                audioSource.PlayOneShot(collectSound);
            else
                AudioSource.PlayClipAtPoint(collectSound, Camera.main.transform.position);

            Destroy(gameObject);
        }
    }
}
