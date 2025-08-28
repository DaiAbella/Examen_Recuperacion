using UnityEngine;

public class Damage : MonoBehaviour
{
    [SerializeField] private int damagePerTick = 5;
    [SerializeField] private float tickRate = 1f; // cada 1 segundo
    [SerializeField] private string playerTag = "Player";

    private float damageTimer = 0f;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
            {
                damageTimer += Time.deltaTime;
                if (damageTimer >= tickRate)
                {
                    playerHealth.TakeDamage(damagePerTick);
                    Debug.Log("💥 Daño aplicado: " + damagePerTick);
                    damageTimer = 0f;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Resetear el temporizador si sale
        if (other.CompareTag(playerTag))
        {
            damageTimer = 0f;
        }
    }
}