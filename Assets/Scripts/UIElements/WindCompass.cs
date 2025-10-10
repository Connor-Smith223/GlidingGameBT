using TMPro;
using UnityEngine;
using static Globals;

public class WindCompass : MonoBehaviour
{
    public Transform Aircraft;
    private Environment Enviro;

    private void Start()
    {
        Enviro = GameObject.FindGameObjectWithTag("Enviro").GetComponent<Environment>();
    }

    private void Update()
    {
        Vector3 WindVector = Enviro.GetWind(Aircraft.transform.position, false);

        float Angle = Mathf.Atan2(WindVector.z, WindVector.x);

        transform.localEulerAngles = new Vector3(0, 0, Mathf.Rad2Deg * Angle - 90);

        float WindSpeed = Mathf.RoundToInt((WindVector.magnitude * 1.94384f) / Scale);

        GetComponentInChildren<TextMeshProUGUI>().text = WindSpeed.ToString();
        GetComponentInChildren<TextMeshProUGUI>().transform.eulerAngles = Vector3.zero;
    }
}
