using UnityEngine;

public class Ballon : MonoBehaviour
{
    public float speed = 3f;
    public float lifeTime = 10f;
    public int points = 10; // puntos por globo

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Sumar puntos
            ScoreManager.Instance.AddPoints(points);

            // Destruir globo
            Destroy(gameObject);
        }
    }
}
