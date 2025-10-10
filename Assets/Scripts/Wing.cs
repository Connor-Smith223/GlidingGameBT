using UnityEngine;
using static Globals;

public class Wing : MonoBehaviour, IAircraftComponent
{
    [Header("Settings")]
    public float LiftAmount;
    public float DragAmount;
    public float CriticalAngle;
    public float DeflectionAngle;
    public float DeflectionSpeed;
    public Vector3 ControlAxis;

    private float CurrentDeflection;
    private float TargetDeflection;
    private Environment Enviro;

    private void Start()
    {
        Enviro = GameObject.FindGameObjectWithTag("Enviro").GetComponent<Environment>();
    }

    private Vector3 Lift(Vector3 Velocity)
    {
        Vector3 RelativeVelocity = transform.InverseTransformVector(Velocity);
        float AngleOfAttack = Mathf.Atan(RelativeVelocity.y / RelativeVelocity.z) + (CurrentDeflection * Mathf.Deg2Rad);

        if (float.IsNaN(AngleOfAttack))
        {
            AngleOfAttack = 0;
        }   

        float Speed = Velocity.magnitude;
        float AoAModifier = -Mathf.Sin(AngleOfAttack);

        float VerticalForce = LiftAmount * AoAModifier * Mathf.Pow(RelativeVelocity.z, 2) * 0.5f * GetAirDensity(transform.position);

        if (RelativeVelocity.z < 0) VerticalForce *= -1;

        if (Mathf.Abs(AngleOfAttack) > CriticalAngle * Mathf.Deg2Rad)
        {
            float OverAngle = Mathf.Abs(AngleOfAttack) - CriticalAngle * Mathf.Deg2Rad;
            float StallMult = Mathf.Max(1 + (OverAngle / 40), 1);

            VerticalForce /= StallMult;
        }

        return transform.up * VerticalForce;
    }

    private Vector3 Drag(Vector3 Velocity)
    {
        float Speed = Velocity.magnitude;
        float DragForce = DragAmount * Mathf.Pow(Speed, 2) * 0.5f * GetAirDensity(transform.position);

        return -Velocity.normalized * DragForce;
    }

    public void Iterate(Rigidbody rb)
    {
        Vector3 Velocity = rb.GetPointVelocity(transform.position) - Enviro.GetWind(transform.position, true);

        Vector3 LiftForce = Lift(Velocity);
        Vector3 DragForce = Drag(Velocity);

        if (float.IsNaN(LiftForce.x))
        {
            Debug.LogWarning("Lift was NaN for " + gameObject.name);

            LiftForce = Vector3.zero;
        }

        Vector3 TotalForce = (LiftForce + DragForce) * UpdateTime;

        rb.AddForceAtPosition(TotalForce, transform.position, ForceMode.Impulse);

        float DeflectionDifference = TargetDeflection - CurrentDeflection;

        CurrentDeflection += Mathf.Clamp(DeflectionDifference, -DeflectionSpeed * Time.deltaTime, DeflectionSpeed * Time.deltaTime);
    }

    public void Deflect(Vector3 Control)
    {
        Vector3 DeflectionTarget = new Vector3(ControlAxis.x * Control.x, ControlAxis.y * Control.y, ControlAxis.z * Control.z);

        TargetDeflection = (DeflectionTarget.x + DeflectionTarget.y + DeflectionTarget.z) * DeflectionAngle;
    }
}
