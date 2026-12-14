using UnityEngine;

public class Aligned : Leaf
{
    private Brain Blackboard;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
    }

    public override State Activate()
    {
        Vector2 AircraftForward = new Vector2(Blackboard.Velocity.x, Blackboard.Velocity.z);
        Vector2 RunwayForward = new Vector2(Blackboard.TouchdownMarker.forward.x, Blackboard.TouchdownMarker.forward.z);

        Vector2 AircraftToRunway = new Vector2(Blackboard.AircraftTransform.position.x, Blackboard.AircraftTransform.position.z) - new Vector2(Blackboard.TouchdownMarker.position.x, Blackboard.TouchdownMarker.position.z + 400);
        Vector2 RunwayToAircraft = new Vector2(Blackboard.TouchdownMarker.position.x, Blackboard.TouchdownMarker.position.z + 400) - new Vector2(Blackboard.AircraftTransform.position.x, Blackboard.AircraftTransform.position.z);

        float AircraftAngleToRunway = Vector2.Angle(AircraftForward, RunwayToAircraft);
        float RunwayAngleToAircraft = Vector2.Angle(RunwayForward, AircraftToRunway);

        if (AircraftAngleToRunway < Blackboard.AlignAngle && RunwayAngleToAircraft < Blackboard.AlignAngle) return State.Success;

        return State.Fail;
    }
}
