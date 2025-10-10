using UnityEngine;

public class Globals : MonoBehaviour
{
    public const float Scale = 0.5f;
    public const float Gravity = 9.81f;
    public const float UpdateTime = 0.02f;

    public const float ThermalChunkSize = 200;

    public static float GetAirTemp(Vector3 Position)
    {
        return 288.15f - (0.0065f * (Position.y / Scale));
    }

    public static float GetAirPressure(Vector3 Position)
    {
        float AltRate = 0.0065f * (Position.y / Scale);

        return 101325 * Mathf.Pow(1 - (AltRate / 288.15f), (9.81f * 0.0289652f) / (8.31446f * 0.0065f));
    }

    public static float GetAirDensity(Vector3 Position)
    {
        return (GetAirPressure(Position) * 0.0289652f) / (8.31446f * GetAirTemp(Position));
    }
}
