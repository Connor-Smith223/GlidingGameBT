using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuHandler : MonoBehaviour
{
    public TextMeshProUGUI FlightTime;
    public TextMeshProUGUI DistanceFlown;
    public TextMeshProUGUI FurthestFlight;
    public TextMeshProUGUI LongestFlight;
    public TextMeshProUGUI HighestAltitudeReached;

    private void Start()
    {
        if (!PlayerPrefs.HasKey("FlightTime"))
        {
            PlayerPrefs.SetFloat("FlightTime", 0);
        }

        if (!PlayerPrefs.HasKey("DistanceFlown"))
        {
            PlayerPrefs.SetFloat("DistanceFlown", 0);
        }

        if (!PlayerPrefs.HasKey("FurthestFlight"))
        {
            PlayerPrefs.SetFloat("FurthestFlight", 0);
        }

        if (!PlayerPrefs.HasKey("LongestFlight"))
        {
            PlayerPrefs.SetFloat("LongestFlight", 0);
        }

        if (!PlayerPrefs.HasKey("HighestAltitudeReached"))
        {
            PlayerPrefs.SetFloat("HighestAltitudeReached", 0);
        }
    }

    public void Play()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void Stats()
    {

    }

    public void Settings()
    {

    }

    public void Exit()
    {
        Application.Quit();
    }
}
