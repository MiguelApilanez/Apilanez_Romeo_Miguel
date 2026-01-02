using UnityEngine;
using UnityEngine.Events;

public class SpecialCoinManager : MonoBehaviour
{
    public static SpecialCoinManager Instance;

    private bool redCoinCollected;
    private bool greenCoinCollected;
    private bool blueCoinCollected;

    [SerializeField] private string coinTag = "SpecialCoin";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        GameObject[] coinObjects = GameObject.FindGameObjectsWithTag(coinTag);

        foreach (GameObject obj in coinObjects)
        {
            SpecialCoin coin = obj.GetComponent<SpecialCoin>();
            coin.onCollected.AddListener(() => OnCoinCollected(coin));
        }
    }

    void OnCoinCollected(SpecialCoin coin)
    {
        if (HasCoin(coin.coinColor)) return;

        switch (coin.coinColor)
        {
            case SpecialCoinColor.Red:
                redCoinCollected = true;
                break;
            case SpecialCoinColor.Green:
                greenCoinCollected = true;
                break;
            case SpecialCoinColor.Blue:
                blueCoinCollected = true;
                break;
        }
    }

    public bool HasCoin(SpecialCoinColor color)
    {
        switch (color)
        {
            case SpecialCoinColor.Red: return redCoinCollected;
            case SpecialCoinColor.Green: return greenCoinCollected;
            case SpecialCoinColor.Blue: return blueCoinCollected;
        }
        return false;
    }
    /*
    public void CollectCoin(SpecialCoinColor color)
    {
        switch (color)
        {
            case SpecialCoinColor.Red:
                redCoinCollected = true;
                UISpecialCoins.Instance.SetCoinCollected(color);
                break;

            case SpecialCoinColor.Green:
                greenCoinCollected = true;
                UISpecialCoins.Instance.SetCoinCollected(color);
                break;

            case SpecialCoinColor.Blue:
                blueCoinCollected = true;
                UISpecialCoins.Instance.SetCoinCollected(color);
                break;
        }
    }
    */
}
