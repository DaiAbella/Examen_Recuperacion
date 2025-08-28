using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PlayFab;
using PlayFab.ClientModels;
using TMPro;

public class PlayFabAuth : MonoBehaviour
{
    [Header("Canvas Panels")]
    public GameObject mainMenuPanel;
    public GameObject registerPanel;
    public GameObject loginPanel;
    public GameObject leaderboardPanel;

    [Header("Register Fields")]
    public TMP_InputField regEmailInput;
    public TMP_InputField regPasswordInput;
    public TMP_InputField regUsernameInput;

    [Header("Login Fields")]
    public TMP_InputField logEmailInput;
    public TMP_InputField logPasswordInput;

    [Header("Leaderboard UI")]
    public TMP_Text leaderboardText;

    private string playFabId;
    private bool isLoggedIn = false;

    void Start()
    {
        ShowPanel(loginPanel);
    }

    #region Panel Handling
    public void ShowPanel(GameObject panel)
    {
        mainMenuPanel.SetActive(false);
        registerPanel.SetActive(false);
        loginPanel.SetActive(false);
        leaderboardPanel.SetActive(false);

        panel.SetActive(true);
    }
    #endregion

    #region Register & Login
    public void RegisterButton()
    {
        var request = new RegisterPlayFabUserRequest
        {
            Email = regEmailInput.text,
            Password = regPasswordInput.text,
            Username = regUsernameInput.text,
            RequireBothUsernameAndEmail = true
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterSuccess, OnError);
    }

    void OnRegisterSuccess(RegisterPlayFabUserResult result)
    {
        isLoggedIn = true;
        playFabId = result.PlayFabId;

        // Guardar DisplayName en PlayFab
        var displayNameRequest = new UpdateUserTitleDisplayNameRequest
        {
          DisplayName = regUsernameInput.text
        };
        PlayFabClientAPI.UpdateUserTitleDisplayName(displayNameRequest, OnDisplayNameUpdated, OnError);

        // Guardar localmente el username
        PlayerPrefs.SetString("Username", regUsernameInput.text);

        // 👉 Cargar leaderboard al terminar registro
        ShowLeaderboard();

        ShowPanel(mainMenuPanel);
    }


    void OnDisplayNameUpdated(UpdateUserTitleDisplayNameResult result)
    {
        Debug.Log("✅ DisplayName actualizado a: " + result.DisplayName);
    }

    public void LoginButton()
    {
        var request = new LoginWithEmailAddressRequest
        {
            Email = logEmailInput.text,
            Password = logPasswordInput.text
        };

        PlayFabClientAPI.LoginWithEmailAddress(request, OnLoginSuccess, OnError);
    }

    void OnLoginSuccess(LoginResult result)
    {
        Debug.Log("✅ Login exitoso!");
        isLoggedIn = true;
        playFabId = result.PlayFabId;

        // Revisar si tiene DisplayName
        PlayFabClientAPI.GetAccountInfo(new GetAccountInfoRequest(), (infoResult) =>
    {
        var displayName = infoResult.AccountInfo.TitleInfo.DisplayName;

            if (string.IsNullOrEmpty(displayName))
            {
                Debug.Log("⚠ Usuario sin DisplayName. Lo actualizamos...");

                string savedUsername = PlayerPrefs.GetString("Username", "Jugador");

                var request = new UpdateUserTitleDisplayNameRequest
                {
                    DisplayName = savedUsername
                };
                PlayFabClientAPI.UpdateUserTitleDisplayName(request, OnDisplayNameUpdated, OnError);
            }
            else
            {
                Debug.Log("DisplayName del usuario: " + displayName);
            }
        }, OnError);

        // 👉 Cargar leaderboard al iniciar sesión
        ShowLeaderboard();

        ShowPanel(mainMenuPanel);
    }

    #endregion

    #region Leaderboard
    public void ShowLeaderboard()
    {
        if (!isLoggedIn)
        {
            leaderboardText.text = "Debes iniciar sesión para ver el Leaderboard";
            return;
        }

        var request = new GetLeaderboardRequest
        {
            StatisticName = "HighScore",
            StartPosition = 0,
            MaxResultsCount = 10
        };

        PlayFabClientAPI.GetLeaderboard(request, OnLeaderboardSuccess, OnError);
    }

    void OnLeaderboardSuccess(GetLeaderboardResult result)
    {
        leaderboardText.text = "Top 10 Leaderboard:\n";
        foreach (var item in result.Leaderboard)
        {
            leaderboardText.text += $"{item.DisplayName} - {item.StatValue}\n";
        }
    }
    #endregion

    #region Game Flow
    public void PlayGame()
    {
        if (!isLoggedIn)
        {
            Debug.Log("Debes iniciar sesión para jugar.");
            return;
        }
        SceneManager.LoadScene("INFINITY");
    }
    #endregion

    void OnError(PlayFabError error)
    {
        Debug.LogError("PlayFab Error: " + error.GenerateErrorReport());
    }
}
