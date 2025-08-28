using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_Text leaderboardText;
    public TMP_Text highScoreText;
    public Button resetButton;

    [Header("Referencia a PlayFab")]
    public PlayFabController playFabController;

    private void Start()
    {
        // asignar las referencias al PlayFabController
        playFabController.leaderboardText = leaderboardText;
        playFabController.highScoreText = highScoreText;

        // conectar botón
        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetClicked);
    }

    private void OnResetClicked()
    {
        playFabController.ResetHighScore();
    }
}
