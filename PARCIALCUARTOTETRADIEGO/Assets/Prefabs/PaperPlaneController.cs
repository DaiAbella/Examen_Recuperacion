using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PaperPlaneController : MonoBehaviour
{
    [Header("Vuelo")]
    [SerializeField] float flapStrength = 6f;      // fuerza al subir
    [SerializeField] float maxRiseSpeed = 7f;      // límite subida
    [SerializeField] float maxFallSpeed = -10f;    // límite caída
    [SerializeField] KeyCode flapKey = KeyCode.Space;

    [Header("Rotación visual")]
    [SerializeField] float tiltMaxUp = 30f;        // grados hacia arriba
    [SerializeField] float tiltMaxDown = -45f;     // grados hacia abajo
    [SerializeField] float tiltLerp = 5f;          // suavizado

    Rigidbody rb;
    bool alive = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;

        // Bloquea que se mueva en X o rote raro
        rb.constraints = RigidbodyConstraints.FreezePositionX |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY;
    }

    void Update()
    {
        if (!alive) return;

        // 🔹 Mientras mantengas presionado "flapKey", el avión sube
        if (Input.GetKey(flapKey))
        {
            var v = rb.velocity;
            v.y = Mathf.Clamp(v.y, -2f, maxRiseSpeed);
            rb.velocity = v;

            // Aplica fuerza continua para subir
            rb.AddForce(Vector3.up * flapStrength * Time.deltaTime, ForceMode.VelocityChange);
        }

        // 🔹 Inclinación según velocidad vertical
        float t = Mathf.InverseLerp(maxFallSpeed, maxRiseSpeed, rb.velocity.y);
        float targetZ = Mathf.Lerp(tiltMaxDown, tiltMaxUp, t);
        var targetRot = Quaternion.Euler(0f, 0f, targetZ);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, tiltLerp * Time.deltaTime);
    }

    void FixedUpdate()
    {
        // Limita la velocidad vertical
        var v = rb.velocity;
        v.y = Mathf.Clamp(v.y, maxFallSpeed, maxRiseSpeed);
        rb.velocity = v;
    }

    public void Kill()
    {
        alive = false;
        rb.velocity = Vector3.zero;
    }
}
