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
        return State.Fail;

        return CurrentState;
    }
}
