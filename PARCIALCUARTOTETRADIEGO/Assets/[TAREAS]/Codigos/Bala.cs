using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class Bala : MonoBehaviour
{
    [SerializeField] private float quitate = 3f; // Tiempo para destruir las partículas
    [SerializeField] private float chanfle = 20f; // Fuerza de empuje

    private void OnCollisionEnter(Collision collision)
    {
        // Verifica si el objeto impactado tiene el tag correcto
        if (collision.transform.CompareTag("Construcción"))
        {
            Rigidbody targetRigidbody = collision.gameObject.GetComponent<Rigidbody>();

            // Aplica una fuerza si el objeto tiene un Rigidbody
            if (targetRigidbody != null)
            {
                // Calcula la dirección del impacto
                Vector3 pushDirection = collision.transform.position - transform.position;
                pushDirection = pushDirection.normalized;

                // Aplica la fuerza al Rigidbody
                targetRigidbody.AddForce(pushDirection * chanfle, ForceMode.Impulse); // Usar ForceMode.Impulse para un golpe instantáneo[1]
            }

            Destroy(this.gameObject);
        }
        else if (collision.transform.CompareTag("Ground"))
        {
            Destroy(this.gameObject);
        }
    }
}

