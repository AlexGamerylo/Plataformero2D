using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;

    private int score = 0;

    public int vidasMax = 3;
    public int vidas = 3;

    void Awake()
    {
        Instance = this;
        vidas = vidasMax;
    }

    void Start()
    {
        if (scoreText != null)
            scoreText.text = "Puntaje: " + score;
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Puntaje: " + score;
    }

    public void SumarVida(int cantidad)
    {
        vidas = Mathf.Min(vidas + cantidad, vidasMax);
        Debug.Log("Vidas: " + vidas);
    }

    public void PerderVida(int cantidad)
    {
        vidas -= cantidad;
        Debug.Log("Vidas: " + vidas);
        if (vidas <= 0)
            GameOver();
    }

    public void GameOver()
    {
        Time.timeScale = 0f; // pausa el juego
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
