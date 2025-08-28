using UnityEngine;

public class RayCotsco : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private Transform aim;

    [Header("Disparo")]
    [SerializeField] private float force = 500f;
    [SerializeField] private GameObject particles;
    [SerializeField] private GameObject bala;
    [SerializeField] private float balaVel;
    [SerializeField] private int daño;
    [SerializeField] private GameObject bulletHolePrefab;

    [Header("Audio")]
    [SerializeField] private AudioClip disparoSound;
    private AudioSource audioSource;

    private RaycastHit hit;
    private float machineCont = 0f;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        machineCont -= Time.deltaTime;

        // Disparo con raycast (clic izquierdo)
        if (Input.GetMouseButton(0))
        {
            TryShoot();
        }

        // Disparo con proyectil (clic derecho)
        if (Input.GetMouseButtonDown(1))
        {
            GameObject cosa = Instantiate(bala, aim.position, bala.transform.rotation);
            Rigidbody rb = cosa.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(transform.forward * balaVel);
            }
        }
    }

    public void TryShoot()
    {
        if (machineCont > 0) return;

        Debug.DrawRay(puntoDisparo.position, puntoDisparo.forward * 100, Color.red);

        if (Physics.Raycast(puntoDisparo.position, puntoDisparo.forward, out hit, 100))
        {
            Debug.Log("Le diste a: " + hit.transform.name);

            if (hit.rigidbody)
            {
                hit.rigidbody.AddForce(-hit.normal * force);
            }

            // Aplicar daño usando tu script VideEnemigo
            VideEnemigo enemigo = hit.transform.GetComponent<VideEnemigo>();
            if (enemigo != null)
            {
                enemigo.Damage(daño);
            }

            // Partículas de impacto
            if (particles != null)
            {
                GameObject efecto = Instantiate(particles, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(efecto, 2f);
            }

            // Agujero de bala (Bullet Hole)
            if (bulletHolePrefab != null)
            {
                GameObject agujero = Instantiate(
                    bulletHolePrefab,
                    hit.point + hit.normal * 0.01f,
                    Quaternion.LookRotation(-hit.normal)
                );
                agujero.transform.SetParent(hit.transform);
                Destroy(agujero, 10f);
            }
        }

        // Sonido de disparo
        if (disparoSound != null)
        {
            audioSource.PlayOneShot(disparoSound);
        }

        machineCont = 0.2f;
    }
}
