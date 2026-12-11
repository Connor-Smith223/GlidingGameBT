using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Concurrent : Node
{
    public override State Activate()
    {
        foreach (Node Child in Children)
        {
            Child.Activate();
        }

        return State.Success;
    }
}