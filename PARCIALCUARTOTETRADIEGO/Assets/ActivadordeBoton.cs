using System.Collections;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ActivadordeBoton : MonoBehaviour
{
    [Header("Botón a activar")]
    public GameObject botonAActivar; // Aquí arrastras el botón desde el Canvas

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Activamos el botón
            if (botonAActivar != null)
                botonAActivar.SetActive(true);

            // Desactivamos este objeto
            gameObject.SetActive(false);
        }
    }
}

