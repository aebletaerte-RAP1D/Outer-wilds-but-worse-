using UnityEngine;

public class Planet : MonoBehaviour
{
    [Header("Gravity Settings")]
    public float gravityRange = 100f;
    public float gravityStrength = 9.8f;

    [Header("Rotation Settings")]
    public bool alignToPlanet = true;

    public float GetDistance(Vector3 position)
    {
        return Vector3.Distance(transform.position, position);
    }

    public bool IsInRange(Vector3 position)
    {
        return GetDistance(position) <= gravityRange;
    }
}