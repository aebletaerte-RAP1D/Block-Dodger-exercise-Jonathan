using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
   public GameObject enemyPrefab;

   [SerializeField] float spawnRate;

   bool gameStarted = false;
   int score = 0;

   Vector2 screenPos;

   [SerializeField] TextMeshProUGUI scoreText;
   [SerializeField] GameObject TapText;

   void spawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);

        Vector2 viewPortPos = new Vector2(randomX, 1f);

        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);

        Instantiate(enemyPrefab, worldPos, Quaternion.identity);

        score++;

        UpdateText(score);
    }

    void StartSpawning()
    {
        InvokeRepeating("spawnEnemy", 0.5f, spawnRate);
    }

    private void Update()
    {
        if (transform.GetComponent<InputSys>().IsPressing(out screenPos) && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
            TapText.SetActive(false);
        }

        UpdateText(score);
    }

    void UpdateText(int score)
    {
        scoreText.text = score.ToString();
    }
}

