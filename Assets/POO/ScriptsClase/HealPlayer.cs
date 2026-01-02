using Unity.FPS.Game;
using UnityEngine;
using Unity.FPS.Gameplay;
//using UnityEngine.InputSystem;


public class HealPlayer : MonoBehaviour
{
    PlayerInputHandler inputHandler;
    Health playerHealth;
    private bool isHealing;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        playerHealth = GetComponent<Health>();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputHandler != null && inputHandler.GetHealthRegeneration())
        {
            isHealing = true;
        }

        if(isHealing)
        {
            playerHealth.Heal(10*Time.deltaTime);
            if(playerHealth.CurrentHealth>= playerHealth.MaxHealth)
            {
                isHealing=false;
            }
        }
    }
}
