using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public EnemyPool enemyPool;
    public float spawnTime = 3f;
    public Transform[] spawnPoints;


    void Start()
    {
        InvokeRepeating ("Spawn", spawnTime, spawnTime);
    }



    void Spawn()
    {
        if(playerHealth.currentHealth <= 0f)
        {
            return;
        }

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        enemyPool.Spawn(point.position, point.rotation);
    }
}
