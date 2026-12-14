using UnityEngine;

public class CorrectLandingSpeed : Leaf
{
    private Brain Blackboard;
    private PIDController Controller;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();

        Controller = new PIDController(Blackboard.LandingSpeedPID);
    }

    public override State Activate()
    {
        float SpeedDifference = Blackboard.LandingSpeed - Blackboard.Speed;

        Blackboard.Throttle = Controller.CalculateDifference(SpeedDifference);

        return CurrentState;
    }
}
