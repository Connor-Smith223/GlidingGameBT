using NUnit.Framework;
using System;
using System.Collections.Generic;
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

    public List<GameObject> MenuPages = new List<GameObject>();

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

        SetPage(0);
    }

    public void SetPage(int PageIndex)
    {
        foreach (GameObject Page in MenuPages)
        {
            Page.SetActive(false);
        }

        MenuPages[PageIndex].SetActive(true);
    }

    public void SetStats()
    {
        TimeSpan FormattedFlightTime = TimeSpan.FromSeconds(PlayerPrefs.GetFloat("FlightTime"));
        FlightTime.text = FormattedFlightTime.Hours + "h " + FormattedFlightTime.Minutes + "m";

        float DistanceFlownF = Mathf.Round(PlayerPrefs.GetFloat("DistanceFlown") / 100) / 10;
        float FurthestFlightF = Mathf.Round(PlayerPrefs.GetFloat("FurthestFlight") / 100) / 10;

        DistanceFlown.text = DistanceFlownF.ToString() + "km";
        FurthestFlight.text = FurthestFlightF.ToString() + "km";

        TimeSpan FormattedLongestFlight = TimeSpan.FromSeconds(PlayerPrefs.GetFloat("LongestFlight"));
        LongestFlight.text = FormattedLongestFlight.Hours + "h " + FormattedLongestFlight.Minutes + "m";

        float HighestAlt = Mathf.Round(PlayerPrefs.GetFloat("HighestAltitudeReached"));

        HighestAltitudeReached.text = HighestAlt.ToString() + "ft";
    }

    public void Return()
    {
        SetPage(0);
    }

    public void Play()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void Stats()
    {
        SetPage(1);
        SetStats();
    }

    public void Settings()
    {
        SetPage(2);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
