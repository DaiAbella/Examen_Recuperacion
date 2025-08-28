using UnityEngine;

public class FishManager : MonoBehaviour
{
    public GameObject fishPrefab;      // Prefab del pez
    public int fishCount = 3;          // Cantidad de peces de este tipo
    public Movimiento.Axis moveAxis = Movimiento.Axis.X;
    public float speed = 2f;
    public float distance = 5f;

    [Header("Rango de separación aleatoria")]
    public float maxSeparationX = 5f;
    public float maxSeparationY = 3f;
    public float maxSeparationZ = 5f;

    private Movimiento[] fishes;

    void Start()
    {
        fishes = new Movimiento[fishCount];

        for (int i = 0; i < fishCount; i++)
        {
            // Posición aleatoria dentro del rango definido
            Vector3 pos = transform.position + new Vector3(
                Random.Range(-maxSeparationX, maxSeparationX),
                Random.Range(-maxSeparationY, maxSeparationY),
                Random.Range(-maxSeparationZ, maxSeparationZ)
            );

            GameObject fishObj = Instantiate(fishPrefab, pos, Quaternion.identity, transform);
            Movimiento fish = fishObj.GetComponent<Movimiento>();

            fish.moveAxis = moveAxis;
            fish.speed = speed;
            fish.distance = distance;

            fishes[i] = fish;
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        foreach (var fish in fishes)
        {
            fish.Move(dt);
        }
    }
}
