using UnityEngine;
using static Globals;

public class VSI : MonoBehaviour
{
    public Transform Aircraft;

    void Update()
    {
        float VerticalSpeed = Aircraft.GetComponent<Rigidbody>().linearVelocity.y / Scale;
        VerticalSpeed *= 196.85f;

        transform.localEulerAngles = new Vector3(0, 0, -VerticalSpeed / 11.25f);
    }
}
