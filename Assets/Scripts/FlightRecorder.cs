using UnityEngine;
using static Globals;

public class FlightRecorder : MonoBehaviour
{
    private float FlightTime;
    private float DistanceFlown;
    private float FurthestFlight;
    private float LongestFlight;
    private float HighestAlt;

    private float ThisFlightTime;
    private float ThisDistanceFlown;
    private float NewHighestAlt;

    [SerializeField] private float DistanceCooldown;
    private float DistanceTimer;
    private Vector2 LastPosition;

    private void Start()
    {
        LastPosition = new Vector2(transform.position.x, transform.position.z);

        FlightTime = PlayerPrefs.GetFloat("FlightTime");
        DistanceFlown = PlayerPrefs.GetFloat("DistanceFlown");
        FurthestFlight = PlayerPrefs.GetFloat("FurthestFlight");
        LongestFlight = PlayerPrefs.GetFloat("LongestFlight");
        HighestAlt = PlayerPrefs.GetFloat("HighestAltitudeReached");
    }

    private void Update()
    {
        ThisFlightTime += Time.deltaTime;
        DistanceTimer -= Time.deltaTime;
        
        if (DistanceTimer < 0)
        {
            DistanceTimer = DistanceCooldown;
            ThisDistanceFlown += (new Vector2(transform.position.x, transform.position.z) - LastPosition).magnitude;
            LastPosition = new Vector2(transform.position.x, transform.position.z);
        }

        float Altitude = transform.position.y / Scale;
        Altitude *= 3.28084f;

        if (Altitude > NewHighestAlt)
        {
            NewHighestAlt = Altitude;
        }
    }

    private void OnApplicationQuit()
    {
        EndFlight();
    }

    private void EndFlight()
    {
        FlightTime += ThisFlightTime;
        DistanceFlown += ThisDistanceFlown;

        FurthestFlight = Mathf.Max(ThisDistanceFlown, FurthestFlight);
        LongestFlight = Mathf.Max(ThisFlightTime, LongestFlight);
        HighestAlt = Mathf.Max(NewHighestAlt, HighestAlt);

        PlayerPrefs.SetFloat("FlightTime", FlightTime);
        PlayerPrefs.SetFloat("DistanceFlown", DistanceFlown);
        PlayerPrefs.SetFloat("FurthestFlight", FurthestFlight);
        PlayerPrefs.SetFloat("LongestFlight", LongestFlight);
        PlayerPrefs.SetFloat("HighestAltitudeReached", HighestAlt);
    }
}
