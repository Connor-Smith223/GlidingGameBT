using UnityEngine;

public class CorrectVelocityVectorHorizontal : Leaf
{
    private Brain Blackboard;

    void Start()
    {
        Blackboard = GetComponentInParent<Brain>();
    }

    public override State Activate()
    {


        return CurrentState;
    }
}
