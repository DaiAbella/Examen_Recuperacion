using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Raycast : MonoBehaviour
{
    [SerializeField] private GameObject bala;
    [SerializeField] private float velBala;
    [SerializeField] private float fuerza;
    [SerializeField] private GameObject salida;
    private Transform shootPoint;
    private Transform aim;
    private RaycastHit hit;

    private float machineCount = 0;

    public void Start()
    {
        shootPoint = transform.parent; // El punto de disparo es el padre de este objeto.
        aim = transform.GetChild(0); // La mira es el primer hijo de este objeto.
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && machineCount <= 0) // Si se presiona el botón izquierdo del mouse Y ha pasado suficiente tiempo desde el último disparo.
        {
            if (Physics.Raycast(shootPoint.position, transform.forward, out hit, 100)) // Lanza un raycast y guarda la información del impacto en 'hit'.
            {
                if (hit.rigidbody) // Si el raycast golpea un objeto con un Rigidbody.
                {
                    hit.rigidbody.AddForce(-hit.normal * fuerza); // Aplica una fuerza al objeto golpeado.
                    GameObject thing = Instantiate(salida, hit.point, salida.transform.rotation); // Crea una marca de impacto.
                    Destroy(thing, 3); // Destruye la marca de impacto después de 5 segundos.
                    thing.transform.SetParent(hit.transform); // Hace que la marca de impacto se mueva con el objeto golpeado.
                }
            }
            machineCount = .5f; // Reinicia el contador para limitar la frecuencia de disparo.
        }

        if (Input.GetMouseButtonDown(0)) // Si se presiona el botón izquierdo del mouse.
        {
            GameObject gunShoot = Instantiate(bala, aim.position, bala.transform.rotation); // Crea una instancia de la bala.
            gunShoot.GetComponent<Rigidbody>().AddForce(transform.forward * velBala); // Aplica una fuerza a la bala para que se mueva.
        }
        machineCount -= Time.deltaTime; // Reduce el contador de frecuencia de disparo con el tiempo.
    }
}