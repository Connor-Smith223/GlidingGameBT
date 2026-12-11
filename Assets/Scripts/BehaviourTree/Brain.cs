using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Brain : MonoBehaviour
{
    public Node RootNode;

    public float Altitude;
    public float Speed;

    public Vector3 WaypointVector;

    public Transform AircraftTransform;

    public float RunwayAngleError;

    public Transform RunwayMarker;

    public bool WheelContact;
}