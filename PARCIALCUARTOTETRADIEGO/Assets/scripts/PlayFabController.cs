using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using TMPro;

public class PlayFabController : MonoBehaviour
{
    [HideInInspector] public TMP_Text leaderboardText; 
    [HideInInspector] public TMP_Text highScoreText;   

    private string playerId;
    private int bestScore;

    void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UpdateHighScoreText();

        if (PlayFabClientAPI.IsClientLoggedIn())
        {
            Debug.Log("Ya hay un usuario logeado, ID: " + PlayerPrefs.GetString("PlayFabId", "Desconocido"));

            PlayFabClientAPI.GetAccountInfo(new GetAccountInfoRequest(), OnAccountInfo, OnError);

            GetLeaderboard();
        }
        else
        {
            Debug.LogError("No hay usuario logeado. Regresa al menú e inicia sesión.");
        }
    }

    void OnAccountInfo(GetAccountInfoResult result)
    {
        if (string.IsNullOrEmpty(result.AccountInfo.TitleInfo.DisplayName))
        {
            Debug.Log("⚠ Usuario no tiene DisplayName configurado.");
        }
        else
        {
            Debug.Log("DisplayName del usuario: " + result.AccountInfo.TitleInfo.DisplayName);
        }
    }

    public void SubmitScore(int score)
    {
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
            UpdateHighScoreText();

            var request = new UpdatePlayerStatisticsRequest
            {
                Statistics = new List<StatisticUpdate> {
                    new StatisticUpdate { StatisticName = "HighScore", Value = bestScore }
                }
            };
            PlayFabClientAPI.UpdatePlayerStatistics(request, OnScoreSent, OnError);
        }
        else
        {
            Debug.Log("No es récord, no se sube.");
        }
    }

    void OnScoreSent(UpdatePlayerStatisticsResult result)
    {
        Debug.Log("✅ Nuevo récord enviado a PlayFab!");
        GetLeaderboard();
    }

    void GetLeaderboard()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "HighScore",
            StartPosition = 0,
            MaxResultsCount = 10
        };
        PlayFabClientAPI.GetLeaderboard(request, OnLeaderboardReceived, OnError);
    }

    void OnLeaderboardReceived(GetLeaderboardResult result)
    {
        if (leaderboardText == null) return;

        leaderboardText.text = "Leaderboard:\n";
        foreach (var entry in result.Leaderboard)
        {
            leaderboardText.text += $"{entry.Position + 1}. {entry.DisplayName}: {entry.StatValue}\n";
        }
    }

    void UpdateHighScoreText()
    {
        if (highScoreText != null)
            highScoreText.text = "HighScore: " + bestScore.ToString();
    }

    public void ResetHighScore()
    {
        bestScore = 0;
        PlayerPrefs.SetInt("BestScore", bestScore);
        UpdateHighScoreText();
        Debug.Log("Récord local reseteado.");
    }

    void OnError(PlayFabError error)
    {
        Debug.LogError("PlayFab Error: " + error.GenerateErrorReport());
    }
}
