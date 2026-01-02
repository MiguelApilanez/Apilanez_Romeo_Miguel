using UnityEngine;
using UnityEngine.Events;


public enum SpecialCoinColor
{
    Red,
    Green,
    Blue
}
public class SpecialCoin : MonoBehaviour
{
    public SpecialCoinColor coinColor;
    public Color redColor = Color.red;
    public Color greenColor = Color.green;
    public Color blueColor = Color.blue;

    private Renderer coinRenderer;

    public UnityEvent onCollected;

    void Awake()
    {
        coinRenderer = GetComponent<Renderer>();
        GetComponent<Collider>().isTrigger = true;
        UpdateColor();
    }
    void OnValidate()
    {
        if (coinRenderer == null)
            coinRenderer = GetComponent<Renderer>();

        UpdateColor();
    }
    void UpdateColor()
    {
        if (coinRenderer == null) return;

        switch (coinColor)
        {
            case SpecialCoinColor.Red:
                coinRenderer.material.color = redColor;
                break;
            case SpecialCoinColor.Green:
                coinRenderer.material.color = greenColor;
                break;
            case SpecialCoinColor.Blue:
                coinRenderer.material.color = blueColor;
                break;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            onCollected.Invoke();
            Destroy(gameObject);
        }

    }
}
