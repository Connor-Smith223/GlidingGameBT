using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static Globals;

public class Aircraft : MonoBehaviour
{
    private List<IAircraftComponent> Components = new List<IAircraftComponent>();
    private List<Wing> ControlSurfaces = new List<Wing>();
    private Rigidbody rb;

    [HideInInspector] public InputAction Pitch;
    [HideInInspector] public InputAction Roll;
    [HideInInspector] public InputAction Yaw;

    [HideInInspector] public InputAction Throttle;

    [HideInInspector] public InputAction Brake;

    [HideInInspector] public InputAction TrimPitch;
    [HideInInspector] public InputAction TrimRoll;
    [HideInInspector] public InputAction ResetTrim;

    public Brain BehaviourTreeBrain;
    private Vector3 Trim;

    public bool BehaviourTreeControl;
    private void Start()
    {
        Pitch = InputSystem.actions.FindAction("Pitch");
        Roll = InputSystem.actions.FindAction("Roll");
        Yaw = InputSystem.actions.FindAction("Yaw");

        Throttle = InputSystem.actions.FindAction("Throttle");

        Brake = InputSystem.actions.FindAction("Brake");

        TrimPitch = InputSystem.actions.FindAction("TrimPitch");
        TrimRoll = InputSystem.actions.FindAction("TrimRoll");
        ResetTrim = InputSystem.actions.FindAction("ResetTrim");

        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = transform.forward * 30;

        foreach (IAircraftComponent Component in GetComponentsInChildren<IAircraftComponent>())
        {
            Components.Add(Component);
        }

        foreach (Wing WingComponent in GetComponentsInChildren<Wing>())
        {
            if (WingComponent.ControlAxis.magnitude > 0)
            {
                ControlSurfaces.Add(WingComponent);
            }
        }

        //rb.linearVelocity = transform.forward * 12;
    }

    private void Update()
    {
        if (ResetTrim.WasPressedThisFrame())
        {
            Trim = Vector3.zero;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity -= new Vector3(0, Gravity, 0) * Globals.Scale * UpdateTime;

        float ThrottleOutput = Throttle.ReadValue<float>();
        float YawOutput = Yaw.ReadValue<float>();

        GetComponentInChildren<Engine>().Throttle += ThrottleOutput * Time.deltaTime;

        Vector3 ControlAxis = new Vector3(-Pitch.ReadValue<float>(), Yaw.ReadValue<float>(), Roll.ReadValue<float>());

        Trim += new Vector3(TrimPitch.ReadValue<float>(), 0, TrimRoll.ReadValue<float>()) * Time.deltaTime * 0.1f;
        Trim = new Vector3(Mathf.Clamp(Trim.x, -1, 1), 0, Mathf.Clamp(Trim.z, -1, 1));

        if (BehaviourTreeControl)
        {
            BehaviourTreeBrain.Process();

            GetComponentInChildren<Engine>().Throttle = BehaviourTreeBrain.Throttle;
            YawOutput = BehaviourTreeBrain.Yaw;

            ControlAxis = new Vector3(-BehaviourTreeBrain.Pitch, BehaviourTreeBrain.Yaw, BehaviourTreeBrain.Roll);
        }

        GetComponentInChildren<NoseWheel>().Rotation = YawOutput;

        BehaviourTreeBrain.WheelContact = false;

        foreach (WheelCollider Collider in GetComponentsInChildren<WheelCollider>())
        {
            Collider.GetWorldPose(out Vector3 Position, out Quaternion Rotation);

            Collider.transform.GetChild(0).transform.position = Position;
            Collider.transform.GetChild(0).transform.rotation = Rotation;

            Collider.motorTorque = 0.01f;

            if (Collider.isGrounded) BehaviourTreeBrain.WheelContact = true;

            if (Brake.IsPressed() || BehaviourTreeBrain.Braking)
            {
                Collider.brakeTorque = 1000000;
            } else
            {
                Collider.brakeTorque = 0;
            }
        }

        foreach (Wing ControlSurface in ControlSurfaces)
        {
            ControlSurface.Deflect(ControlAxis + Trim);
        }

        foreach (IAircraftComponent Component in Components)
        {
            Component.Iterate(rb);
        }
    }
}
