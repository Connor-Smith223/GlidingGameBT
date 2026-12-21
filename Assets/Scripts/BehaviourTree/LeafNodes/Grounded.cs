using UnityEngine;

public class Grounded : Leaf
{
    private Brain Blackboard;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
    }

    public override State Activate()
    {
        if (Blackboard.WheelContact)
        {
            if (!Blackboard.Landed)
            {
                Blackboard.Landed = true;
                print(Mathf.Abs(Mathf.Round((Blackboard.AircraftTransform.GetComponent<Rigidbody>().linearVelocity.y / Globals.Scale) * 196.85f)) + "fpm touchdown");
                print(Mathf.Abs(Blackboard.TouchdownMarker.InverseTransformPoint(Blackboard.AircraftTransform.position).x / Globals.Scale) + "m from centreline");
            }
            return State.Success;
        }
        return State.Fail;
    }
}
