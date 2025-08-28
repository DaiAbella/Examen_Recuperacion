using UnityEngine;

public class EnemyChaser : MonoBehaviour
{
    [Header("Patrullaje")]
    [SerializeField] private float patrolRange = 3f;
    [SerializeField] private float patrolSpeed = 2f;
    private Vector3 patrolStartPos;
    private bool movingRight = true;

    [Header("Detección y ataque")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float explosionDistance = 2f;
    [SerializeField] private int damage = 20;
    [SerializeField] private GameObject explosionVFX;

    private Transform player;
    private bool hasExploded = false;

    private void Start()
    {
        patrolStartPos = transform.position;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    private void Update()
    {
        if (hasExploded || player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            // Perseguir al jugador
            ChasePlayer();

            if (distanceToPlayer <= explosionDistance)
            {
                Explode();
            }
        }
        else
        {
            // Patrullar
            Patrol();
        }
    }

    private void Patrol()
    {
        float patrolLimit = patrolRange / 2f;
        float direction = movingRight ? 1 : -1;

        transform.Translate(Vector3.right * direction * patrolSpeed * Time.deltaTime);

        float distanceFromStart = transform.position.x - patrolStartPos.x;

        if (movingRight && distanceFromStart >= patrolLimit)
            movingRight = false;
        else if (!movingRight && distanceFromStart <= -patrolLimit)
            movingRight = true;
    }

    private void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * chaseSpeed * Time.deltaTime;
    }

    private void Explode()
    {
        hasExploded = true;

        // Instanciar VFX
        if (explosionVFX != null)
            Instantiate(explosionVFX, transform.position, Quaternion.identity);

        // Hacer daño
            Health playerHealth = player.GetComponent<Health>();
        if (playerHealth != null)
            playerHealth.TakeDamage(damage);

        // Destruir enemigo
        Destroy(gameObject);
    }
}