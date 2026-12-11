using UnityEngine;

public class Stopped : Leaf
{
    private Brain Blackboard;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
    }

    public override State Activate()
    {
        if (Blackboard.Speed < 0.1f)
        {
            CurrentState = State.Success;
        }
        else
        {
            CurrentState = State.Fail;
        }

        return CurrentState;
    }
}
