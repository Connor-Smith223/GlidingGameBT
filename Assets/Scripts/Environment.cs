using UnityEngine;
using System.Collections.Generic;
using static Globals;

public class Environment : MonoBehaviour
{
    public float SeedX;
    public float SeedY;

    public float MaxWindSpeed;

    private int ThermalIndex;

    private void Start()
    {
        //SeedX = Random.Range(-100000, 100000) / 100;
        //SeedY = Random.Range(-100000, 100000) / 100;
    }

    private float ThermalStrength(Vector3 Position)
    {
        Vector2 Chunk = new Vector2((int)(Position.x / 200), (int)(Position.z / 200));

        Vector2[] AdjacentChunks =
        {
            Chunk + new Vector2(1, 1),
            Chunk + new Vector2(1, 0),
            Chunk + new Vector2(1, -1),
            Chunk + new Vector2(0, 1),
            Chunk + new Vector2(0, 0),
            Chunk + new Vector2(0, -1),
            Chunk + new Vector2(-1, 1),
            Chunk + new Vector2(-1, 0),
            Chunk + new Vector2(-1, -1),
        };

        List<Thermal> AdjacentThermals = new List<Thermal>();

        GameObject[] Thermals = GameObject.FindGameObjectsWithTag("Thermal");

        foreach (GameObject Thermal in Thermals)
        {
            Vector2 ThermalChunk = Thermal.GetComponent<Thermal>().Chunk;

            bool Found = false;

            foreach (Vector2 AdjacentChunk in AdjacentChunks)
            {
                if (ThermalChunk == AdjacentChunk) { 
                    AdjacentThermals.Add(Thermal.GetComponent<Thermal>());

                    Found = true;

                    break;
                }
            }

            if (Found) continue;
        }

        float UpdraftPower = 0;

        foreach (Thermal Thermal in AdjacentThermals) {
            Vector2 FlatPos = new Vector2(Position.x, Position.z);
            Vector2 FlatThermalPos = new Vector2(Thermal.transform.position.x, Thermal.transform.position.z);

            float Distance = Vector2.Distance(FlatPos, FlatThermalPos);

            if (Distance > Thermal.Radius) continue;
            if (Position.y > Thermal.Height) continue;

            float DistanceMod = Mathf.Pow(1 - (Distance / Thermal.Radius), 1/2);
            UpdraftPower += (Thermal.CoreStrength - Thermal.EdgeStrength) * DistanceMod + Thermal.EdgeStrength;
        }

        return UpdraftPower;
    }

    private float SlopeStrength(Vector3 Position, Vector2 WindVector)
    {
        // Raycast Collision
        string[] Layers = { "Terrain" };
        LayerMask Mask = LayerMask.GetMask(Layers);

        RaycastHit RayHit;
        Vector3 RayOrigin = Position;
        Vector3 RayDestination = new Vector3(Position.x, 0, Position.z);
        Ray RayToCast = new Ray(RayOrigin, RayDestination - RayOrigin);

        // Cast ray, break if we find an obstruction
        if (Physics.Raycast(RayToCast, out RayHit, (RayOrigin - RayDestination).magnitude, Mask))
        {
            Vector3 Normal = RayHit.normal;
            Vector3 Tangent = new Vector3(WindVector.x, 1, WindVector.y);
            Vector3 RelativeNormal = Vector3.ProjectOnPlane(Normal, Tangent);

            float Strength = Mathf.Min(Mathf.Abs(RelativeNormal.x * 100) / RayHit.distance, 1);

            return WindVector.magnitude * RelativeNormal.x * Strength;
        }

        return 0;
    }

    private Vector3 FindMountainBase(Vector3 MountainPeak, Vector2 WindVector)
    {
        Vector3 TestPosition = MountainPeak + new Vector3(WindVector.x, 0, WindVector.y).normalized * MountainPeak.y;

        // Steepness Finder
        string[] Layers = { "Terrain" };
        LayerMask Mask = LayerMask.GetMask(Layers);

        RaycastHit RayHit;
        Vector3 RayOrigin = TestPosition;
        Vector3 RayDestination = new Vector3(MountainPeak.x, 0, MountainPeak.z);
        Ray RayToCast = new Ray(RayOrigin, RayDestination - RayOrigin);

        // Cast ray, break if we find an obstruction
        if (Physics.Raycast(RayToCast, out RayHit, (RayOrigin - RayDestination).magnitude, Mask))
        {
            return RayHit.point;
        }

        return Vector3.zero;
    }

    private float WaveStrength(Vector3 Position, Vector2 WindVector)
    {
        float WaveLength = WindVector.magnitude * 300;
        float MountainHeight = (8000 / 3.28084f) * Scale;

        Vector3 MountainPeak = Vector3.zero;

        bool Found = false;
        bool Mountain = true;

        while (Mountain)
        {
            // Mountain Finder
            string[] Layers = { "Terrain" };
            LayerMask Mask = LayerMask.GetMask(Layers);

            Vector3 CheckPosition = new Vector3(Position.x, MountainHeight, Position.z);

            RaycastHit RayHit;
            Vector3 RayOrigin = CheckPosition;
            Vector3 RayDestination = CheckPosition - (new Vector3(WindVector.x, 0, WindVector.y).normalized * WaveLength * 3);
            Ray RayToCast = new Ray(RayOrigin, RayDestination - RayOrigin);

            // Cast ray, break if we find an obstruction
            if (Physics.Raycast(RayToCast, out RayHit, (RayOrigin - RayDestination).magnitude, Mask))
            {
                MountainPeak = RayHit.point;
                MountainHeight += 50;
                Found = true;
            }
            else
            {
                Mountain = false;
            }
        }

        if (!Found) return 0;

        Vector3 MountainBase = FindMountainBase(MountainPeak, WindVector);

        float HeightDifference = MountainPeak.y - MountainBase.y;
        float LengthDifference = Vector2.Distance(new Vector2(MountainBase.x, MountainBase.z), new Vector2(MountainPeak.x, MountainPeak.z));

        WaveLength = WindVector.magnitude * 300;
        float Amplitude = HeightDifference * Mathf.Sqrt(WindVector.magnitude);

        float Distance = Vector3.Distance(MountainPeak, Position);
        float WaveAltAtDistance = Mathf.Sin((WaveLength / Distance) * 2 * Mathf.PI) * Amplitude + MountainPeak.y;
        float VerticalComponentAtDistance = -Mathf.Cos((WaveLength / Distance) * 2 * Mathf.PI);
        float MaxDistance = WaveLength * 3;

        float LiftSpeed = 15;
        float WaveDispersion = 1500;
        float AltDifference = Mathf.Abs(WaveAltAtDistance - Position.y);

        float AltMod = Mathf.Clamp(1 - (AltDifference / WaveDispersion), 0, 1);
        float DistanceMod = Mathf.Clamp(1 - (Distance / MaxDistance), 0, 1);
        float Lift = LiftSpeed * VerticalComponentAtDistance * DistanceMod * AltMod;

        return Lift;
    }

    public Vector3 GetWind(Vector3 Position, bool Updrafts)
    {
        float WindX = Mathf.PerlinNoise1D(SeedX + Time.timeSinceLevelLoad / 3000) * 2 - 1;
        float WindY = Mathf.PerlinNoise1D(SeedY + Time.timeSinceLevelLoad / 3000) * 2 - 1;

        float Updraft = 0;

        if (Updrafts)
        {
            Updraft += ThermalStrength(Position);
            Updraft += SlopeStrength(Position, new Vector2(WindX, WindY) * MaxWindSpeed);
            //Updraft += WaveStrength(Position, new Vector2(WindX, WindY) * MaxWindSpeed);
        }

        return new Vector3(WindX * MaxWindSpeed, Updraft, WindY * MaxWindSpeed);
    }

    private void Update()
    {
        GameObject[] Thermals = GameObject.FindGameObjectsWithTag("Thermal");

        ThermalIndex %= Thermals.Length;
        Thermals[ThermalIndex].GetComponent<Thermal>().UpdateChunk();
    }
}
