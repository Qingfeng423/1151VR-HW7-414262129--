using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject bronzePrefab;

    [Header("可調整參數")]
    public float spawnInterval = 1.0f; // 產生間隔（秒）
    public float fallSpeed = 5f;     // 掉落速度
    public float spawnY = 6f;        // 畫面頂端高度
    public float minX = -6f;         // 畫面最左
    public float maxX = 6f;          // 畫面最右

    public GameDirector director;
    private float timer = 0f;

    void Update()
    {
        if (director != null && director.isGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        float randX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randX, spawnY, 0f);

        int pick = Random.Range(0, 3);
        GameObject targetPrefab = pick == 0 ? goldPrefab : (pick == 1 ? silverPrefab : bronzePrefab);
        if (targetPrefab == null) return;

        GameObject coin = Instantiate(targetPrefab, spawnPos, Quaternion.identity);
        CoinDrop drop = coin.GetComponent<CoinDrop>();
        if (drop != null)
        {
            drop.fallSpeed = fallSpeed;
            drop.director = director;
        }
    }
}