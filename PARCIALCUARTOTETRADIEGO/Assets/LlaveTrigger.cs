using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LlaveTrigger : MonoBehaviour
{
    [SerializeField] private GameObject objetoADesaparecer; // El objeto que quieres ocultar/desactivar al tomar la llave

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Desactivar la llave (este objeto)
            gameObject.SetActive(false);

            // Desactivar el objeto asignado
            if (objetoADesaparecer != null)
            {
                objetoADesaparecer.SetActive(false);
            }

            Debug.Log("Llave recogida y objeto desaparecido.");
        }
    }
}