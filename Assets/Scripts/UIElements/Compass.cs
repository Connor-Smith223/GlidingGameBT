using UnityEngine;

public class Compass : MonoBehaviour
{
    public Transform Aircraft;

    private void Update()
    {
        transform.localEulerAngles = new Vector3(0, 0, Aircraft.eulerAngles.y);
    }
}
