using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class Bullet : MonoBehaviour
{
    public float speed = 30f;
    public float lifetime = 5f;
    public float hitCheckDistancePerFrame = 0.5f;
    public LayerMask hitMask = ~0;

    public AudioSource audioSource;      // düþmana çarpýnca çalacak ses
    public AudioClip hitEnemySound;

    float lifeTimer;
    Vector3 moveDirection;

    // C# event: düþmana çarpýldýðýnda dýþarýya bildir
    public static event Action<GameObject> EnemyHit;

    // UnityEvent inspector için
    [Serializable] public class HitUnityEvent : UnityEvent<RaycastHit?> { }
    public HitUnityEvent onHit;

    public void Initialize(Vector3 origin, Vector3 direction, float speedOverride = -1f, float lifeOverride = -1f)
    {
        transform.position = origin;
        transform.rotation = Quaternion.LookRotation(direction);
        moveDirection = direction.normalized;
        if (speedOverride > 0) speed = speedOverride;
        if (lifeOverride > 0) lifetime = lifeOverride;
        lifeTimer = lifetime;
    }

    void OnEnable()
    {
        lifeTimer = lifetime;
    }

    void Update()
    {
        float travel = speed * Time.deltaTime;
        float rayDist = Mathf.Max(travel, hitCheckDistancePerFrame);

        if (Physics.Raycast(transform.position, moveDirection, out RaycastHit hit, rayDist, hitMask))
        {
            HandleHit(hit);
            return;
        }

        transform.position += moveDirection * travel;
        lifeTimer -= Time.deltaTime;

        if (lifeTimer <= 0f)
            Recycle();
    }

    void HandleHit(RaycastHit hitInfo)
    {
        if (hitInfo.collider != null && hitInfo.collider.CompareTag("Enemy"))
        {
            if (audioSource != null && hitEnemySound != null)
                audioSource.PlayOneShot(hitEnemySound);

            PoolableEnemyV2 enemy = hitInfo.collider.GetComponent<PoolableEnemyV2>();
            if (enemy != null)
                enemy.Die(); // artýk sadece coroutine çalýþacak

            // Skor event
            EnemyHit?.Invoke(hitInfo.collider.gameObject);
        }

        onHit?.Invoke(hitInfo);
        Recycle(); // sadece mermi havuza dönsün, enemy ile ilgili yok etme yok
    }

    void Recycle()
    {
        if (BulletPool.Instance != null)
            BulletPool.Instance.ReturnBullet(this);
        else
            Destroy(gameObject);
    }
}
