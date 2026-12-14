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
        if (Blackboard.Velocity.magnitude < 0.1f)
        {
            CurrentState = State.Success;

            print("landed");
        }
        else
        {
            CurrentState = State.Fail;
        }

        return CurrentState;
    }
}
