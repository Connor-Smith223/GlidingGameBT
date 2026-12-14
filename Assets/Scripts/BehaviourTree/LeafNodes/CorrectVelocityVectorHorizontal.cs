using UnityEngine;

public class CorrectVelocityVectorHorizontal : Leaf
{
    private Brain Blackboard;
    private PIDController RollAngleController;
    private PIDController RollController;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
        RollAngleController = new PIDController(Blackboard.DescentRollAnglePID);
        RollController = new PIDController(Blackboard.DescentRollControlPID);
    }

    public override State Activate()
    {
        float Distance = (Blackboard.AircraftTransform.position - Blackboard.TouchdownMarker.position).magnitude;
        float OverrunDistance = Mathf.Clamp(400 - Distance, 0, 400);

        Vector2 RunwayForward = new Vector2(Blackboard.TouchdownMarker.forward.x, Blackboard.TouchdownMarker.forward.z);
        Vector2 AircraftToRunway = new Vector2(Blackboard.AircraftTransform.position.x, Blackboard.AircraftTransform.position.z) - new Vector2(Blackboard.TouchdownMarker.position.x, Blackboard.TouchdownMarker.position.z + OverrunDistance);
        float RunwayAngleToAircraft = Vector2.SignedAngle(RunwayForward, AircraftToRunway);

        Vector2 Offset = new Vector2(Blackboard.TouchdownMarker.right.x, Blackboard.TouchdownMarker.right.z).normalized * Mathf.Clamp(RunwayAngleToAircraft * Blackboard.DescentCentrePower * Mathf.Min(1, Distance / 200), -500, 500);

        Vector2 VelocityVector = new Vector2(Blackboard.Velocity.x, Blackboard.Velocity.z);
        Vector2 TargetVelocity = new Vector2(Blackboard.TouchdownMarker.transform.position.x + Offset.x, Blackboard.TouchdownMarker.transform.position.z + Offset.y + OverrunDistance) - new Vector2(Blackboard.AircraftTransform.position.x, Blackboard.AircraftTransform.position.z);

        float BearingToWaypoint = Vector2.SignedAngle(VelocityVector, TargetVelocity);

        float RollAngle = Mathf.Clamp(RollAngleController.CalculateDifference(BearingToWaypoint), -Blackboard.RollAngle, Blackboard.RollAngle);

        float MyRoll = Blackboard.AircraftTransform.localEulerAngles.z;
        if (MyRoll > 180) MyRoll -= 360;

        float RollDifference = RollAngle - MyRoll;

        Blackboard.Roll = RollController.CalculateDifference(-RollDifference);

        return CurrentState;
    }
}
