using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance { get; private set; }

    [Header("Pool Settings")]
    public GameObject bulletPrefab;
    public int initialSize = 20;
    public Transform poolParent;

    Queue<Bullet> pool = new Queue<Bullet>();

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        Instance = this;
        if (poolParent == null) poolParent = this.transform;
        WarmUp();
    }

    void WarmUp()
    {
        for (int i = 0; i < initialSize; i++)
            CreateAndEnqueue();
    }

    Bullet CreateAndEnqueue()
    {
        var go = Instantiate(bulletPrefab, poolParent);
        go.SetActive(false);
        var bullet = go.GetComponent<Bullet>();
        if (bullet == null)
        {
            Debug.LogError("Bullet prefab içinde Bullet component yok!");
            bullet = go.AddComponent<Bullet>();
        }
        pool.Enqueue(bullet);
        return bullet;
    }

    public Bullet GetBullet()
    {
        if (pool.Count == 0) CreateAndEnqueue();
        var b = pool.Dequeue();
        b.gameObject.SetActive(true);
        return b;
    }

    public void ReturnBullet(Bullet b)
    {
        b.gameObject.SetActive(false);
        pool.Enqueue(b);
    }
}

