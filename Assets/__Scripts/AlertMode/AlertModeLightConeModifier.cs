using UnityEngine;

public class AlertModeLightConeModifier : MonoBehaviour
{
    public Color colorToSwitchTo = Color.red;

    private LightCone lightCone;
    private Color originalColor;

    void Start()
    {
        // Buscar específicamente el LightCone
        lightCone = GetComponentInChildren<LightCone>(true);

        if (lightCone == null)
        {
            return;
        }
        
        originalColor = lightCone.color;

        AlertModeManager.alertModeStatusChangeDelegate += AlertModeStatusChange;
    }

    private void OnDestroy()
    {
        AlertModeManager.alertModeStatusChangeDelegate -= AlertModeStatusChange;
    }

    void AlertModeStatusChange(bool alertMode)
    {
        if (lightCone == null) return;

        if (alertMode)
        {
            Color c = colorToSwitchTo;

            // mantener alpha original
            c.a = originalColor.a;

            lightCone.color = c; }
        else
        {
            lightCone.color = originalColor;
        }
    }
}