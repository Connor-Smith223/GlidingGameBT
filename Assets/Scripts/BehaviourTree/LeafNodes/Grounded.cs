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
        if (Blackboard.WheelContact) return State.Success;
        return State.Fail;
    }
}
