using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Sequence : Node // Iterate actions until one fails or all succeed
{
    public override State Activate()
    {
        foreach (Node Child in Children)
        {
            State Outcome = Child.Activate();

            if (Outcome != State.Success) return Outcome;
        }

        return State.Success;
    }
}