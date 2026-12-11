using UnityEngine;

public class AlignToRunway : Leaf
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
