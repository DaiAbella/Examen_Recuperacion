using UnityEngine;

public class RoomSpawner : MonoBehaviour
{
    public EnemyPool enemyPool;
    public Transform[] spawnPoints;
    public ControladorGrupoCuarto controladorGrupo; // <- Aquí lo agregamos

    private void Start()
    {
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        foreach (Transform point in spawnPoints)
        {
            GameObject enemigo = enemyPool.GetEnemy(point.position);

            // Asignar el controlador al enemigo
            VideEnemigo scriptEnemigo = enemigo.GetComponent<VideEnemigo>();
            if (scriptEnemigo != null && controladorGrupo != null)
            {
                scriptEnemigo.SetControladorGrupo(controladorGrupo);
            }
        }
    }
}
