using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI 元件（TextMeshPro）")]
    public TMP_Text moneyText;
    public TMP_Text timerText;

    [Header("遊戲設定")]
    public float timeLeft = 60f;
    public int money = 0;
    public bool isGameOver = false;

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            isGameOver = true;
            Debug.Log("時間結束！最終金錢：" + money);
        }

        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        if (isGameOver) return;
        money += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = $"Money: ${money}";

        if (timerText != null)
            timerText.text = $"Time: {Mathf.CeilToInt(timeLeft)}";
    }
}