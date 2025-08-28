using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Respawn")]
    [SerializeField] private Transform respawnPoint; // Punto inicial al que volver
    private CharacterController charController;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;
        charController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // Verificar si el jugador ha caído por debajo del límite
        if (transform.position.y < -40f && !IsDead)
        {
            Debug.Log("El jugador ha caído fuera del mapa.");
            Die();
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log($"Daño recibido: {amount}. Vida actual: {currentHealth}");

        if (IsDead)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        Debug.Log($"Curado: {amount}. Vida actual: {currentHealth}");
    }

    private void Die()
    {
        Debug.Log("El jugador ha muerto.");

        // Teletransportar al punto de respawn
        StartCoroutine(RespawnPlayer());
    }

    private IEnumerator RespawnPlayer()
    {
        // Opcional: esperar 1 segundo antes de reaparecer
        yield return new WaitForSeconds(1f);

        // Reiniciar vida
        currentHealth = maxHealth;

        // Resetear posición del CharacterController correctamente
        if (charController != null)
        {
            charController.enabled = false; // IMPORTANTE: desactivar antes de mover
            transform.position = respawnPoint.position;
            charController.enabled = true;
        }
        else
        {
            transform.position = respawnPoint.position;
        }

        Debug.Log("Jugador reaparecido en el punto inicial.");
    }
}