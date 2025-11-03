using System.Collections;
using UnityEngine;

public class PoolableEnemyV2 : MonoBehaviour
{
    int health = 3;
    EnemyPool pool;

    public void SetPool(EnemyPool p)
    {
        pool = p;
    }

    public void OnSpawned()
    {
        health = 3;
        gameObject.SetActive(true); // spawn olduðunda aktif ol
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0) Die();
    }

    public void Die()
    {
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {

        yield return new WaitForSeconds(0.5f); // yarým saniye bekle
        if (pool != null)
            pool.ReturnToPool(gameObject);
        else
            gameObject.SetActive(false);
    }
}
