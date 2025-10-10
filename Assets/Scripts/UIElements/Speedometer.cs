using UnityEngine;
using static Globals;

public class Speedometer : MonoBehaviour
{
    private Environment Enviro;
    public Transform Aircraft;

    private void Start()
    {
        Enviro = GameObject.FindGameObjectWithTag("Enviro").GetComponent<Environment>();
    }

    void Update()
    {
        float Speed = ((Aircraft.GetComponent<Rigidbody>().linearVelocity) - Enviro.GetWind(Aircraft.transform.position, true)).magnitude / Scale;
        Speed *= 1.94384f;

        transform.localEulerAngles = new Vector3(0, 0, -Speed * 2.25f - 90);
    }
}
