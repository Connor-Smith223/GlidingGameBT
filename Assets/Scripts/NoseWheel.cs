using UnityEngine;

public class NoseWheel : MonoBehaviour
{
    public float Rotation;
    public float SteeringAngle;

    // Update is called once per frame
    void Update()
    {
        GetComponent<WheelCollider>().steerAngle = -Rotation * SteeringAngle;
    }
}
