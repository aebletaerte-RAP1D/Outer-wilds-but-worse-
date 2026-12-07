using UnityEngine;
using UnityEngine.InputSystem;

public class SC_FlightPickup : MonoBehaviour
{
    private bool playerNearby;
    private SC_PlayerFlight playerFlight;

    void OnTriggerEnter(Collider other)
    {
        SC_PlayerFlight flight =
            other.GetComponentInParent<SC_PlayerFlight>();

        if (flight != null)
        {
            playerNearby = true;
            playerFlight = flight;
        }
    }

    void OnTriggerExit(Collider other)
    {
        SC_PlayerFlight flight =
            other.GetComponentInParent<SC_PlayerFlight>();

        if (flight != null)
        {
            playerNearby = false;
            playerFlight = null;
        }
    }

    void Update()
    {
        if (playerNearby &&
            playerFlight != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            playerFlight.UnlockFlight();

            Destroy(gameObject);
        }
    }
}
