using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControladorDeBotones : MonoBehaviour
{
    public GameObject canvasFinal;

    public void ActivarCanvas()
    {
        if (canvasFinal != null)
        {
            canvasFinal.SetActive(true);
            Debug.Log("Canvas activado desde OnClick.");
        }
        else
        {
            Debug.LogError(" No se asignó el Canvas.");
        }
    }

    public void salir()
    {
        Application.Quit();
    }
}