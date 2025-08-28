using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VideEnemigo : MonoBehaviour
{
    [SerializeField] private int vida = 100;

    private ControladorGrupoCuarto controladorGrupo;

    // Método para asignar el controlador desde otro script
    public void SetControladorGrupo(ControladorGrupoCuarto controlador)
    {
        controladorGrupo = controlador;
    }

    public void Damage(int damage)
    {
        Debug.Log("Daño recibido: " + damage);
        vida -= damage;
        Debug.Log("Vida restante: " + vida);

        if (vida <= 0)
        {
            Debug.Log("Enemigo destruido");

            // Avisar al controlador que este enemigo fue eliminado
            if (controladorGrupo != null)
            {
                controladorGrupo.EnemigoEliminado();
            }

            Destroy(this.gameObject);
        }
    }
}