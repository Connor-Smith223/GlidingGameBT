using UnityEngine;

public class CorrectCruiseSpeed : Leaf
{
    private Brain Blackboard;
    private PIDController Controller;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();

        Controller = new PIDController(Blackboard.CruiseSpeedPID);
    }

    public override State Activate()
    {
        float SpeedDifference = Blackboard.CruiseSpeed - Blackboard.Speed;

        Blackboard.Throttle = Controller.CalculateDifference(SpeedDifference);

        return CurrentState;
    }
}
