using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] EnemyHealth prefab;
    [SerializeField] int prewarmCount = 20;
    [SerializeField] int totalPoolSize = 50;

    ObjectPool<EnemyHealth> pool;

    void Awake()
    {
        pool = new ObjectPool<EnemyHealth>(
            createFunc: CreateEnemy,
            actionOnGet: null,
            actionOnRelease: enemy => enemy.gameObject.SetActive(false),
            actionOnDestroy: enemy => Destroy(enemy.gameObject),
            collectionCheck: true,
            defaultCapacity: prewarmCount,
            maxSize: totalPoolSize);

        int count = Mathf.Clamp(prewarmCount, 0, totalPoolSize);
        var initialEnemies = new EnemyHealth[count];

        for (int i = 0; i < count; i++)
        {
            initialEnemies[i] = pool.Get();
        }
        foreach (EnemyHealth enemy in initialEnemies)
        {
            pool.Release(enemy);
        }
    }

    EnemyHealth CreateEnemy()
    {
        EnemyHealth enemy = Instantiate(prefab, transform);
        enemy.OwnerPool = this;
        return enemy;
    }

    public EnemyHealth Spawn(Vector3 position, Quaternion rotation)
    {
        EnemyHealth enemy = pool.Get();
        enemy.transform.SetPositionAndRotation(position, rotation);
        enemy.gameObject.SetActive(true);
        return enemy;
    }

    public void Return(EnemyHealth enemy)
    {
        if (enemy.OwnerPool != this || !enemy.gameObject.activeSelf)
        {
            return;
        }
        pool.Release(enemy);
    }

    private void OnDestroy()
    {
        pool?.Clear();
    }
}
