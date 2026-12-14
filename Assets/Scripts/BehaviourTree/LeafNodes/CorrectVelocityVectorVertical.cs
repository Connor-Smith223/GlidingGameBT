using UnityEngine;

public class CorrectVelocityVectorVertical : Leaf
{
    private Brain Blackboard;
    private PIDController PitchController;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
        PitchController = new PIDController(Blackboard.VerticalVelocityPID);
    }

    public override State Activate()
    {
        Vector3 VelocityVector = Blackboard.Velocity;
        Vector3 TargetVelocity = Blackboard.TouchdownMarker.transform.position - Blackboard.AircraftTransform.position;

        Quaternion VelocityRotation = Quaternion.LookRotation(VelocityVector, Vector3.up);
        Quaternion TargetRotation = Quaternion.LookRotation(TargetVelocity, Vector3.up);

        Quaternion RelativeRotation = Quaternion.Inverse(VelocityRotation) * TargetRotation;

        Blackboard.Pitch = PitchController.CalculateDifference(RelativeRotation.x * Mathf.Rad2Deg);

        return CurrentState;
    }
}
