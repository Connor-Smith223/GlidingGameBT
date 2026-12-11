using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Node : MonoBehaviour
{
    public enum State
    {
        Success,
        Fail,
        Ongoing,
    }

    public List<Node> Children;
    public State CurrentState;

    public virtual State Activate()
    {
        return CurrentState;
    }
}