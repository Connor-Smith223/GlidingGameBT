using UnityEngine;
using static Globals;

public class Altimeter : MonoBehaviour
{
    public Transform Aircraft;
    public float AltScale;

    void Update()
    {
        float Altitude = Aircraft.position.y / Scale;
        Altitude *= 3.28084f;

        transform.localEulerAngles = new Vector3(0, 0, (-Altitude / AltScale) * 36 - 90);
    }
}
