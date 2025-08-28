using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public PlayFabController playFabController; 
    public GameObject gameOverPanel; // asigna aquí tu panel

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DeathZone"))
        {
            GameOver();
        }
    }

    void GameOver()
    {
        int finalScore = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
        Debug.Log("Jugador muerto! Puntaje final: " + finalScore);

        if (playFabController != null)
            playFabController.SubmitScore(finalScore);

        // mostrar panel de Game Over
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        
        Time.timeScale = 0f; 
    }

    // botón Restart del panel llamará esto
    public void RestartGame()
    {
        Time.timeScale = 1f; // reanudar tiempo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
