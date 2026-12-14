using UnityEngine;

public class CorrectAltitude : Leaf
{
    private Brain Blackboard;
    private PIDController PitchAngleController;
    private PIDController PitchController;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
        PitchAngleController = new PIDController(Blackboard.WaypointPitchAnglePID);
        PitchController = new PIDController(Blackboard.WaypointPitchControlPID);
    }

    public override State Activate()
    {
        float AltitudeDifference = Blackboard.WaypointVector.y - Blackboard.AircraftTransform.position.y;

        float PitchAngle = Mathf.Clamp(PitchAngleController.CalculateDifference(AltitudeDifference), -Blackboard.DescentAngle, Blackboard.ClimbAngle);

        float MyPitch = Blackboard.AircraftTransform.localEulerAngles.x;

        if (MyPitch > 180) MyPitch -= 360;

        float PitchDifference = PitchAngle + MyPitch;

        Blackboard.Pitch = PitchController.CalculateDifference(PitchDifference);

        print(PitchDifference);

        return CurrentState;
    }
}
