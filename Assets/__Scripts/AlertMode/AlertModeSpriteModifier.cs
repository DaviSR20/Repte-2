using UnityEngine;

public class AlertModeSpriteModifier : MonoBehaviour
{
    public Color colorToSwitchTo = Color.red;
    public Sprite spriteToSwitchTo;

    [Range(0,1)]
    public float colorBlend = 1;

    private SpriteRenderer[] sprites;

    private Color[] originalColors;
    private Sprite[] originalSprites;

    void Start()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();

        originalColors = new Color[sprites.Length];
        originalSprites = new Sprite[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalColors[i] = sprites[i].color;
            originalSprites[i] = sprites[i].sprite;
        }

        AlertModeManager.alertModeStatusChangeDelegate += AlertModeStatusChange;
    }

    private void OnDestroy()
    {
        AlertModeManager.alertModeStatusChangeDelegate -= AlertModeStatusChange;
    }

    void AlertModeStatusChange(bool alertMode)
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            if (alertMode)
            {
                sprites[i].sprite = spriteToSwitchTo;

                sprites[i].color =
                    Color.Lerp(
                        originalColors[i],
                        colorToSwitchTo,
                        colorBlend
                    );
            }
            else
            {
                sprites[i].sprite = originalSprites[i];
                sprites[i].color = originalColors[i];
            }
        }
    }
}