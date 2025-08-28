using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BotonCurar : MonoBehaviour
{
    [Header("Referencia al jugador")]
    [SerializeField] private Health jugadorHealth;

    [Header("Cuánto se cura")]
    [SerializeField] private int cantidadCura = 25;

    [Header("Botón que usará esta acción")]
    [SerializeField] private Button botonCurar;

    private void Start()
    {
        if (botonCurar != null)
        {
            botonCurar.onClick.RemoveAllListeners();
            botonCurar.onClick.AddListener(CurarJugador);
        }
        else
        {
            Debug.LogWarning("No se asignó el botón en el script BotonCurar.");
        }
    }

    private void CurarJugador()
    {
        if (jugadorHealth != null)
        {
            jugadorHealth.Heal(cantidadCura);

            // Desactivar el botón después de usarlo
            if (botonCurar != null)
                botonCurar.interactable = false;
        }
    }
}