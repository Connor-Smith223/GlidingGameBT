using UnityEngine;

public class WaterFX : MonoBehaviour
{
    private void Update()
    {
        transform.position = new Vector3(Camera.main.transform.position.x, transform.position.y, Camera.main.transform.position.z);
    }
}
