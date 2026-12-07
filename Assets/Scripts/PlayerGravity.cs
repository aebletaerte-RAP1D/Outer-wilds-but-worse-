using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SC_PlayerGravity : MonoBehaviour
{
    public Planet[] planets;
    public Planet currentPlanet;

    public float rotationSpeed = 5f;

    private Rigidbody rb;
    private SC_PlayerFlight playerFlight;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerFlight = GetComponent<SC_PlayerFlight>();

        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        // Disable planetary gravity while flying
        if (playerFlight != null && playerFlight.isFlying)
        {
            currentPlanet = null;
            return;
        }

        FindClosestPlanet();

        if (currentPlanet == null)
            return;

        Vector3 toCenter =
            (currentPlanet.transform.position - transform.position).normalized;

        rb.AddForce(
            toCenter * currentPlanet.gravityStrength,
            ForceMode.Acceleration
        );

        if (currentPlanet.alignToPlanet)
        {
            Quaternion targetRotation =
                Quaternion.FromToRotation(transform.up, -toCenter)
                * transform.rotation;

            Quaternion newRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRotation);
        }
    }

    void FindClosestPlanet()
    {
        Planet closest = null;
        float closestDistance = float.MaxValue;

        foreach (Planet planet in planets)
        {
            if (planet == null)
                continue;

            float distance =
                planet.GetDistance(transform.position);

            if (distance <= planet.gravityRange &&
                distance < closestDistance)
            {
                closestDistance = distance;
                closest = planet;
            }
        }

        currentPlanet = closest;
    }
}