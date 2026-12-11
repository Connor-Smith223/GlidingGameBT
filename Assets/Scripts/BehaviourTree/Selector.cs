using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Selector : Node // Iterate actions until one succeeds or all fail
{
    public override State Activate()
    {
        foreach (Node Child in Children)
        {
            State Outcome = Child.Activate();

            if (Outcome != State.Fail) return Outcome;
        }

        return State.Success;
    }
}