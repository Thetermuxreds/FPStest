using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    private int score = 0;

    void OnEnable()
    {
        Bullet.EnemyHit += OnEnemyHit;
    }

    void OnDisable()
    {
        Bullet.EnemyHit -= OnEnemyHit;
    }

    void OnEnemyHit(GameObject enemy)
    {
        score += 10; // skor artýr
        scoreText.text = score.ToString();
    }
}
