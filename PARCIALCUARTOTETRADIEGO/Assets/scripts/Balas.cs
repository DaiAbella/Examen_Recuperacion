using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class Balas : MonoBehaviour
{
    [SerializeField] private float RetDestruye = 2f;

    [SerializeField] private float fuerzaEmpuje = 10f;

    void Start()
    {
        // Destruye la bala después de RetDestruye segundos, incluso si no golpea nada.
        Destroy(gameObject, RetDestruye);
    }

    private void OnCollisionEnter(Collision collision)
    {

        Debug.Log("Colisión con: " + collision.transform.name);

        if (collision.transform.CompareTag("Enemigo"))
        {

            Rigidbody targetRigidbody = collision.gameObject.GetComponent<Rigidbody>();

            if (targetRigidbody != null)
            {

                Vector3 EmpujeDirection = collision.transform.position - transform.position;
                EmpujeDirection = EmpujeDirection.normalized;

                targetRigidbody.AddForce(EmpujeDirection * fuerzaEmpuje, ForceMode.Impulse);

            }
            Destroy(collision.gameObject);  //Comentado, por que no es seguro destruir desde aca

            Destroy(this.gameObject);
        }

        else if (collision.transform.CompareTag("Ground"))
        {

            Destroy(this.gameObject);

        }
    }
}