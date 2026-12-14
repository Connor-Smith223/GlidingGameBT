using UnityEngine;

public class PIDController
{
    private Vector3 PID;
    private float IntegralValue;
    private float DerivativeValue;

    public PIDController(Vector3 PIDSettings)
    {
        PID = PIDSettings;
        IntegralValue = 0;
        DerivativeValue = 0;
    }

    public void Reset()
    {
        IntegralValue = 0;
        DerivativeValue = 0;
    }

    public float CalculateDifference(float Difference)
    {
        IntegralValue = Mathf.Clamp(IntegralValue, -1, 1);

        float ProportionalResponse = Difference * PID.x;
        float IntegralResponse = IntegralValue + (Difference * PID.y);
        float DerivativeResponse = (Difference - DerivativeValue) * PID.z;

        DerivativeResponse /= Mathf.Max(Time.deltaTime, 0.005f);

        IntegralValue += Difference * PID.y * Time.deltaTime;
        DerivativeValue = Difference;

        return ProportionalResponse + IntegralResponse + DerivativeResponse;
    }
}