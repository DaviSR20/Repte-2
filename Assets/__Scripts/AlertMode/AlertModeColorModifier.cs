using UnityEngine;

public class AlertModeColorModifier : MonoBehaviour
{
    private Renderer rend;

    private Color originalEmission;

    void Start()
    {
        rend = GetComponent<Renderer>();

        originalEmission =
            rend.materials[0].GetColor("_EmissionColor");

        AlertModeManager.alertModeStatusChangeDelegate += AlertModeStatusChange;
    }

    private void OnDestroy()
    {
        AlertModeManager.alertModeStatusChangeDelegate -= AlertModeStatusChange;
    }

    void AlertModeStatusChange(bool alertMode)
    {
        if (alertMode)
        {
            rend.materials[0]
                .SetColor("_EmissionColor", Color.red);
        }
        else
        {
            rend.materials[0]
                .SetColor("_EmissionColor", originalEmission);
        }
    }
}