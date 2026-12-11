using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCount : MonoBehaviour
{
    int startCoin = 0;
    //  int startCoin = 0;

    //float delayPerCoin;
    [SerializeField] private float coinsPerSecond = 25f;

    [Header("time")]
    float currentDisplayedCoin = 0f;
    int lastAddedCoin = 0;

    private CoinSpawner coinSpawner;
    // Start is called before the first frame update
    private void Awake()
    {
        coinSpawner = GetComponent<CoinSpawner>();
    }
    void Start()
    {
        StartCoroutine(CountCoinRoutine());
    }

    IEnumerator CountCoinRoutine()
    {
        int targetCoins = GameManager.Instance.ReachedCoin;

        //if (targetCoins <= 0)
        //{
        //    FinishCounting();
        //    yield break;
        //}

       

        // Vòng lặp chạy cho đến khi giá trị hiển thị đạt targetCoins
        while (lastAddedCoin < targetCoins)
        {
            // Tăng giá trị dựa trên tốc độ cố định coinsPerSecond
            currentDisplayedCoin = Mathf.MoveTowards(currentDisplayedCoin, targetCoins, coinsPerSecond * Time.deltaTime);

            int currentIntCoin = Mathf.FloorToInt(currentDisplayedCoin);
            int delta = currentIntCoin - lastAddedCoin;

            if (delta > 0)
            {
                GameMechanics.Add(delta); // Cộng phần chênh lệch vào UI/Mechanics
                lastAddedCoin = currentIntCoin;
            }

            yield return null; // Chạy mượt theo từng khung hình (FPS)
        }

        coinSpawner?.Spawn(() =>
        {
            GameManager.Instance.totalCoin += GameManager.Instance.ReachedCoin;
            PlayerPrefs.SetInt(Constans.coinSaveKey, GameManager.Instance.totalCoin);
            PlayerPrefs.Save();
        });
    }
}


