using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moneda : MonoBehaviour
{
    [SerializeField] private int monValor;

    [SerializeField] private float radio;

    [SerializeField] private LayerMask Player;
    
    private bool check1 = false;
    
    private bool check2 = false;


    private void OnMouseEnter()
    {

        check1 = true;

    }

    private void OnMouseExit()
    {

        check1 = false;

    }


    void Update()
    {

        check2 = Physics.CheckSphere(this.transform.position, radio, Player);


        if (Input.GetKeyDown(KeyCode.E) && check1 && check2)
        {

            GameManager.Instance.moneda += monValor;

            Destroy(this.gameObject);

        }
    }


    private void OnDrawGizmosSelected()
    {

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(this.transform.position, radio);

    }
}
