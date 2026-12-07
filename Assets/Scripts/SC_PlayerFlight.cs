using UnityEngine;
using UnityEngine.InputSystem;

public class SC_PlayerFlight : MonoBehaviour
{
    [Header("Flight Ability")]
    public bool flightUnlocked = false;
    public bool isFlying = false;

    void Update()
    {
        // Press F to toggle flight after unlocking it
        if (flightUnlocked &&
            Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            isFlying = !isFlying;

            Debug.Log(isFlying ? "Flight enabled" : "Flight disabled");
        }
    }

    public void UnlockFlight()
    {
        flightUnlocked = true;
        isFlying = true;

        Debug.Log("Flight ability unlocked!");
    }
}
