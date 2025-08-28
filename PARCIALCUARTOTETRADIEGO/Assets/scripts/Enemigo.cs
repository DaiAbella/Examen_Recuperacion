using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemigo : MonoBehaviour
{
    private Transform jugador;

    private NavMeshAgent agente;

    [SerializeField] private float radio;

    public LayerMask playerMask;

    private Vector3 originPoint;
    
    private Vector3 charRot;

    private void Start()
    {
        originPoint = transform.position;

        agente = GetComponent<NavMeshAgent>();

        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        charRot = transform.localRotation.eulerAngles;
    }

    private void Update()
    {
        if (Physics.CheckSphere(transform.position, radio, playerMask))
        {

            agente.SetDestination(jugador.position);

            agente.stoppingDistance = 3;

        }
        else
        {

            agente.SetDestination(originPoint);

            agente.stoppingDistance = 0;

        }
        if (transform.position == originPoint)
        {

            transform.localRotation = Quaternion.Euler(charRot);

        }
    }

    private void OnDrawGizmosSelected()
    {

        Gizmos.DrawWireSphere(transform.position, radio);

    }
}
