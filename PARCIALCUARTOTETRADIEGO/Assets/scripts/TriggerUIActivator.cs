using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteraccionConUI : MonoBehaviour
{
    [Header("Referencia al botón de Canvas")]
    public Button uiButton;

    [Header("Objeto que se ocultará (ej: la puerta)")]
    public GameObject objetoAOcultar;

    [Header("Objeto que se mostrará (ej: la palanca)")]
    public GameObject objetoAMostrar;

    [Header("Sonido al activar (opcional)")]
    public AudioClip sonidoActivacion;
    private AudioSource audioSource;

    [Header("Efecto visual al activar (opcional)")]
    public GameObject efectoVisual; // Puede ser un ParticleSystem o cualquier efecto

    private void Start()
    {
        if (uiButton != null)
        {
            uiButton.onClick.RemoveAllListeners();
            uiButton.onClick.AddListener(CambiarEstadoObjetos);
        }
        else
        {
            Debug.LogWarning("No se asignó el botón en el script.");
        }

        // Añadir un AudioSource dinámicamente si se necesita
        if (sonidoActivacion != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    private void CambiarEstadoObjetos()
    {
        // Ocultar el objeto
        if (objetoAOcultar != null)
            objetoAOcultar.SetActive(false);

        // Mostrar el objeto
        if (objetoAMostrar != null)
            objetoAMostrar.SetActive(true);

        // Reproducir el sonido si hay uno asignado
        if (sonidoActivacion != null && audioSource != null)
            audioSource.PlayOneShot(sonidoActivacion);

        // Activar el efecto visual si hay uno asignado
        if (efectoVisual != null)
        {
            efectoVisual.SetActive(true);

            // Si es un sistema de partículas, lo reiniciamos
            ParticleSystem ps = efectoVisual.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Stop();
                ps.Play();
            }
        }

        //  Desactivar el botón después de usarlo
        if (uiButton != null)
            uiButton.interactable = false;
    }
}