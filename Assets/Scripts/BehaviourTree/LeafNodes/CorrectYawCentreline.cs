using UnityEngine;

public class CorrectYawCentreline : Leaf
{
    private Brain Blackboard;
    private PIDController YawAngleController;
    private PIDController YawController;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();

        YawAngleController = new PIDController(Blackboard.RollingYawAnglePID);
        YawController = new PIDController(Blackboard.RollingYawControlPID);
    }

    public override State Activate()
    {
        float CentrelineOffset = Blackboard.AircraftTransform.InverseTransformPoint(Blackboard.TouchdownMarker.transform.position).x;

        float YawAngle = YawAngleController.CalculateDifference(CentrelineOffset);

        float MyYaw = Blackboard.AircraftTransform.localEulerAngles.y;
        if (MyYaw > 180) MyYaw -= 360;

        float YawDifference = YawAngle - MyYaw;

        print(YawDifference);

        Blackboard.Yaw = YawController.CalculateDifference(-YawDifference);

        return CurrentState;
    }
}
