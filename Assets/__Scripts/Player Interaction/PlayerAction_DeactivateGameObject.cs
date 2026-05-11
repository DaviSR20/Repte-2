using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAction_DeactivateGameObject : PlayerAction
{
    public GameObject gameObjectToDeactivate;
    public override void Action()
    {
        if (gameObjectToDeactivate != null)
        {
            // Parar sonido
            AudioSource audioSource =
                gameObjectToDeactivate.GetComponentInParent<AudioSource>();
            
            if (audioSource != null)
            {
                audioSource.Stop();
            }

            // Desactivar barrera
            gameObjectToDeactivate.SetActive(false);
        }
    }
}