using UnityEngine;

public class NoseWheel : MonoBehaviour
{
    public float Rotation;
    public float SteeringAngle;

    // Update is called once per frame
    void Update()
    {
        transform.localEulerAngles = new Vector3(0, -Rotation * SteeringAngle, 0);
    }
}
