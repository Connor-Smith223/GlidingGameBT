using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Inverter : Node
{
    public override State Activate()
    {
        CurrentState = Children[0].Activate();

        if (CurrentState == State.Success) return State.Fail;
        if (CurrentState == State.Fail) return State.Success;

        return CurrentState;
    }
}