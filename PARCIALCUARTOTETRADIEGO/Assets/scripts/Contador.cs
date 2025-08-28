using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Contador : MonoBehaviour
{
    private TextMeshProUGUI contador;

    private void Start()
    {
        contador = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        contador.text = "Sonic Dolares x " + GameManager.Instance.moneda.ToString();
    }
}
