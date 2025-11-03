using UnityEngine;
using System.Collections.Generic;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] int initialCount = 5;

    private List<GameObject> pool = new List<GameObject>();

    void Start()
    {
        // Havuzu baþta oluþtur, hepsini inactive yap
        for (int i = 0; i < initialCount; i++)
        {
            GameObject obj = Instantiate(enemyPrefab);
            obj.SetActive(false);

            PoolableEnemyV2 enemy = obj.GetComponent<PoolableEnemyV2>();
            if (enemy != null)
                enemy.SetPool(this);

            pool.Add(obj);
        }
    }

    public GameObject GetFromPool(Vector3 pos, Quaternion rot)
    {
        // Havuzdaki ilk pasif objeyi al
        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.transform.SetPositionAndRotation(pos, rot);
                obj.SetActive(true);

                PoolableEnemyV2 enemy = obj.GetComponent<PoolableEnemyV2>();
                if (enemy != null) enemy.OnSpawned();

                return obj;
            }
        }

        // Tüm objeler aktifse **yeni yaratma yok**, sadece null dön
        return null;
    }

    public void ReturnToPool(GameObject obj)
    {
        // Destroy yok, sadece pasif yap
        obj.SetActive(false);
    }
}
