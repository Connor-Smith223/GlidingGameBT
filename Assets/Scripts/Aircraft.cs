using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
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

    [HideInInspector] public InputAction TrimPitch;
    [HideInInspector] public InputAction TrimRoll;
    [HideInInspector] public InputAction ResetTrim;

    private Vector3 Trim;

    private void Start()
    {
        Pitch = InputSystem.actions.FindAction("Pitch");
        Roll = InputSystem.actions.FindAction("Roll");
        Yaw = InputSystem.actions.FindAction("Yaw");

        Throttle = InputSystem.actions.FindAction("Throttle");

        TrimPitch = InputSystem.actions.FindAction("TrimPitch");
        TrimRoll = InputSystem.actions.FindAction("TrimRoll");
        ResetTrim = InputSystem.actions.FindAction("ResetTrim");

        rb = GetComponent<Rigidbody>();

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
        rb.linearVelocity -= new Vector3(0, Gravity, 0) * Scale * UpdateTime;

        Trim += new Vector3(TrimPitch.ReadValue<float>(), 0, TrimRoll.ReadValue<float>()) * Time.deltaTime * 0.1f;
        Trim = new Vector3(Mathf.Clamp(Trim.x, -1, 1), 0, Mathf.Clamp(Trim.z, -1, 1));

        GetComponentInChildren<Engine>().Throttle += Throttle.ReadValue<float>() * Time.deltaTime;
        GetComponentInChildren<NoseWheel>().Rotation = Yaw.ReadValue<float>();

        Vector3 ControlAxis = new Vector3(-Pitch.ReadValue<float>(), Yaw.ReadValue<float>(), Roll.ReadValue<float>()) + Trim;

        foreach (Wing ControlSurface in ControlSurfaces)
        {
            ControlSurface.Deflect(ControlAxis);
        }

        foreach (IAircraftComponent Component in Components)
        {
            Component.Iterate(rb);
        }
    }
}
