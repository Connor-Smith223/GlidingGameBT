using UnityEngine;

public class Horizon : MonoBehaviour
{
    [Header("Reference")]
    public Transform Aircraft;
    public Transform HorizontalAxis;
    public Transform VerticalAxis;

    private void Update()
    {
        HorizontalAxis.localEulerAngles = new Vector3(0, 0, Aircraft.eulerAngles.z);
        VerticalAxis.localEulerAngles = new Vector3(-Aircraft.eulerAngles.x, 0, 0);
    }
}
