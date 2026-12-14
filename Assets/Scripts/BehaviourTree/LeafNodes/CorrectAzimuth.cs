using UnityEngine;

public class CorrectAzimuth : Leaf
{
    private Brain Blackboard;
    private PIDController RollAngleController;
    private PIDController RollController;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
        RollAngleController = new PIDController(Blackboard.WaypointRollAnglePID);
        RollController = new PIDController(Blackboard.WaypointRollControlPID);
    }

    public override State Activate()
    {
        Vector2 PositionDifference = new Vector2(Blackboard.WaypointVector.x, Blackboard.WaypointVector.z) - new Vector2(Blackboard.AircraftTransform.position.x, Blackboard.AircraftTransform.position.z);

        float BearingToWaypoint = Vector2.SignedAngle(new Vector2(Blackboard.AircraftTransform.forward.x, Blackboard.AircraftTransform.forward.z), PositionDifference);

        float RollAngle = Mathf.Clamp(RollAngleController.CalculateDifference(BearingToWaypoint), -Blackboard.RollAngle, Blackboard.RollAngle);

        float MyRoll = Blackboard.AircraftTransform.localEulerAngles.z;
        if (MyRoll > 180) MyRoll -= 360;

        float RollDifference = RollAngle - MyRoll;

        Blackboard.Roll = RollController.CalculateDifference(-RollDifference);

        return CurrentState;
    }
}
