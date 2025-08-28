using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControladorGrupoCuarto : MonoBehaviour
{
    [SerializeField] private int enemigosTotales = 6; // Ajusta según cuántos enemigos hay en este grupo
    [SerializeField] private GameObject llaveDelGrupo;

    private int enemigosRestantes;

    private void Start()
    {
        enemigosRestantes = enemigosTotales;
        if (llaveDelGrupo != null)
            llaveDelGrupo.SetActive(false); // Que no esté visible al inicio
    }

    public void EnemigoEliminado()
    {
        enemigosRestantes--;

        if (enemigosRestantes <= 0)
        {
            Debug.Log("¡Todos los enemigos del grupo eliminados! Activando llave.");
            if (llaveDelGrupo != null)
            {
                llaveDelGrupo.SetActive(true);
            }
        }
    }
}