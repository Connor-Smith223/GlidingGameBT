using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static Globals;

public class Engine : MonoBehaviour, IAircraftComponent
{
    public float EngineForce;

    public float Throttle;

    public void Iterate(Rigidbody rb)
    {
        Throttle = Mathf.Clamp01(Throttle);

        rb.AddForceAtPosition(transform.forward * Throttle * EngineForce, transform.position, ForceMode.Impulse);
    }
}
