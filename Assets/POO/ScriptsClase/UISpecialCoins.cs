using UnityEngine;
using UnityEngine.UI;

public class UISpecialCoins : MonoBehaviour
{
    public static UISpecialCoins Instance;

    public Image redIcon;
    public Image greenIcon;
    public Image blueIcon;

    [Range(0f, 1f)]
    public float alphaNotCollected = 0.3f;

    void Awake()
    {
        Instance = this;
        SetIconAlpha(redIcon, false);
        SetIconAlpha(greenIcon, false);
        SetIconAlpha(blueIcon, false);
    }
    public void SetCoinCollected(SpecialCoinColor color)
    {
        switch (color)
        {
            case SpecialCoinColor.Red:
                SetIconAlpha(redIcon, true);
                break;
            case SpecialCoinColor.Green:
                SetIconAlpha(greenIcon, true);
                break;
            case SpecialCoinColor.Blue:
                SetIconAlpha(blueIcon, true);
                break;
        }
    }
    void SetIconAlpha(Image img, bool collected)
    {
        Color color = img.color;
        color.a = collected ? 1f : alphaNotCollected;
        img.color = color;
    }
}