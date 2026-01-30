using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private GameObject batPrefab;

    [Header("Pool Size")]
    [SerializeField] private int zombieCount = 30;
    [SerializeField] private int batCount = 15;

    private Queue<GameObject> zombiePool = new();
    private Queue<GameObject> batPool = new();

    void Awake()
    {
        CreatePool(zombiePrefab, zombieCount, zombiePool);
        CreatePool(batPrefab, batCount, batPool);
    }

    private void CreatePool(GameObject prefab, int count, Queue<GameObject> pool)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    // ====== GET ======
    public GameObject GetZombie()
    {
        return GetFromPool(zombiePool, zombiePrefab);
    }

    public GameObject GetBat()
    {
        return GetFromPool(batPool, batPrefab);
    }

    private GameObject GetFromPool(Queue<GameObject> pool, GameObject prefab)
    {
        if (pool.Count == 0)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            return obj;
        }

        GameObject enemy = pool.Dequeue();
        enemy.SetActive(true);
        return enemy;
    }

    // ====== RETURN ======
    public void ReturnZombie(GameObject enemy)
    {
        enemy.SetActive(false);
        zombiePool.Enqueue(enemy);
    }

    public void ReturnBat(GameObject enemy)
    {
        enemy.SetActive(false);
        batPool.Enqueue(enemy);
    }
}
