using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Conversation : MonoBehaviour
{
    public Dialogos[] dialogo;

    public GameObject dialogueManager;

    public TextMeshProUGUI nombre;

    public TextMeshProUGUI texto;

    public Image personaje1;

    public Image personaje2;

    public Image caja;

    private bool inside;

    public float radius;

    public LayerMask playerMask;

    private int currentDialogIndex = 0; // Índice del diálogo actual

    private void Update()
    {
        inside = Physics.CheckSphere(transform.position, radius, playerMask);

        if (Input.GetKeyDown(KeyCode.E) && inside)
        {
            dialogueManager.SetActive(true);

            // Imprimir el índice del diálogo que se está mostrando
            Debug.Log("Mostrando diálogo con índice: " + currentDialogIndex);

            // Mostrar el diálogo actual
            nombre.text = dialogo[currentDialogIndex].nombre;

            texto.text = dialogo[currentDialogIndex].texto;
            
            personaje1.sprite = dialogo[currentDialogIndex].personaje1;
            
            personaje2.sprite = dialogo[currentDialogIndex].personaje2;
            
            caja.sprite = dialogo[currentDialogIndex].caja;

            // Forzar la actualización del Canvas
            Canvas.ForceUpdateCanvases();

            // Avanzar al siguiente diálogo
            currentDialogIndex++;
            Debug.Log("Índice actual del diálogo: " + currentDialogIndex);

            if (currentDialogIndex >= dialogo.Length)
            {
                Debug.Log("Se han mostrado todos los diálogos.");

                dialogueManager.SetActive(false); // Desactivar el manager
                
                currentDialogIndex = 0; // Reiniciar para comenzar desde el principio (opcional)
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}