using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Brain : MonoBehaviour
{
    public Node RootNode;

    // Inputs
    [HideInInspector] public bool WheelContact;
    [HideInInspector] public bool Landed;
    [HideInInspector] public float Altitude;
    [HideInInspector] public float Speed;
    [HideInInspector] public float RunwayAngleError;
    [HideInInspector] public Vector3 WaypointVector;
    [HideInInspector] public Vector3 Velocity;

    // Variables
    [Header("Variables")]
    public float LandingSpeed;
    public float CruiseSpeed;
    public float AlignAngle;
    public float WaypointAltitude;
    public float WaypointDistance;
    public float ClimbAngle;
    public float DescentAngle;
    public float RollAngle;
    public float DescentCentrePower;

    // PID Variables
    [Header("PIDs")]
    public Vector3 LandingSpeedPID;
    public Vector3 CruiseSpeedPID;
    public Vector3 WaypointPitchAnglePID;
    public Vector3 WaypointPitchControlPID;
    public Vector3 WaypointRollAnglePID;
    public Vector3 WaypointRollControlPID;

    public Vector3 VerticalVelocityPID;
    public Vector3 DescentRollAnglePID;
    public Vector3 DescentRollControlPID;

    public Vector3 RollingYawAnglePID;
    public Vector3 RollingYawControlPID;

    // Info
    [Header("References")]
    public Transform TouchdownMarker;
    public Transform AircraftTransform;

    // Outputs
    [HideInInspector] public bool Braking;
    [HideInInspector] public float Pitch;
    [HideInInspector] public float Yaw;
    [HideInInspector] public float Roll;
    [HideInInspector] public float Throttle;

    private void Start()
    {
        WaypointVector = TouchdownMarker.position + TouchdownMarker.forward * WaypointDistance + new Vector3(0, WaypointAltitude, 0);
    }

    public void Process()
    {
        Braking = false;
        Pitch = 0;
        Yaw = 0;
        Roll = 0;
        Throttle = 0;
        Velocity = GetComponentInParent<Rigidbody>().linearVelocity;
        Speed = (Velocity.magnitude / Globals.Scale) * 1.94384f;

        RootNode.Activate();
    }
}