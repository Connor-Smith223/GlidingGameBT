using UnityEngine;

public class Brake : Leaf
{
    private Brain Blackboard;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
    }

    public override State Activate()
    {
        Blackboard.Braking = true;

        return CurrentState;
    }
}
