using UnityEngine;

public enum CoinType { Gold1000, Silver100, Bronze10 }

public class CoinDrop : MonoBehaviour
{
    public CoinType coinType = CoinType.Bronze10;
    public float fallSpeed = 5f;
    public float destroyY = -6f;
    public GameDirector director;

    void Update()
    {
        if (director != null && director.isGameOver) return;

        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (director != null && director.isGameOver) return;

        if (other.CompareTag("Player"))
        {
            int amount = coinType == CoinType.Gold1000 ? 1000 :
                         coinType == CoinType.Silver100 ? 100 : 10;

            director?.AddMoney(amount);
            Destroy(gameObject);
        }
    }
}