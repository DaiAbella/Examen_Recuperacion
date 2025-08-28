using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class WeatherController : MonoBehaviour
{
    public BackgroundScroller bgScroller; 
    public TMP_Text cityText;
    public string[] cities = { "London", "Tokyo", "New York", "Paris", "Sydney", "Mexico City", "Rio de Janeiro", "Berlin", "Moscow", "Seoul" };
    public string apiKey = "0e7280f9a0d540b485f40742251708";

    private string selectedCity;

    void Start()
    {
        // Elegir ciudad aleatoria
        selectedCity = cities[Random.Range(0, cities.Length)];

        // Mostrar ciudad en TextMeshPro
        if (cityText != null)
            cityText.text = $"Ciudad: {selectedCity}";

        StartCoroutine(GetWeather(selectedCity));
    }

    IEnumerator GetWeather(string city)
    {
        string url = $"https://api.weatherapi.com/v1/current.json?key={apiKey}&q={city}&aqi=no";
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error al obtener clima: " + request.error);
        }
        else
        {
            string json = request.downloadHandler.text;
            ParseWeather(json);
        }
    }

    void ParseWeather(string json)
    {
        WeatherAPIResponse data = JsonUtility.FromJson<WeatherAPIResponse>(json);

        // Obtener hora local
        int hour = data.location.localtime_hour;

        // Determinar tema según hora
        if (hour >= 20 || hour < 5) // 8pm a 4am
            bgScroller.SetTema(BackgroundScroller.Theme.Noche);
        else if (hour >= 5 && hour < 16) // 5am a 4pm
            bgScroller.SetTema(BackgroundScroller.Theme.Soleado);
        else // 16 a 19
            bgScroller.SetTema(BackgroundScroller.Theme.Atardecer);

        Debug.Log($"Ciudad: {selectedCity}, Hora local: {hour}, Tema aplicado: {bgScroller.GetTema()}");
    }
}

[System.Serializable]
public class Condition
{
    public string text;
}

[System.Serializable]
public class Current
{
    public Condition condition;
}

[System.Serializable]
public class Location
{
    public string name;
    public string localtime; // ejemplo: "2025-08-16 22:45"

    public int localtime_hour
    {
        get
        {
            string[] parts = localtime.Split(' ')[1].Split(':');
            return int.Parse(parts[0]);
        }
    }
}

[System.Serializable]
public class WeatherAPIResponse
{
    public Location location;
    public Current current;
}
