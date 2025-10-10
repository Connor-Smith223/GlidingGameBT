using UnityEngine;

public static class Noise
{

    public static float[,] GenerateNoiseMap(int mapWidth, int mapHeight, int seed, float scale, int octaves, float persistence, float lacunarity, Vector2 Offset)
    {
        float[,] noiseMap = new float[mapWidth, mapHeight];

        System.Random prng = new System.Random(seed);
        Vector2[] OctaveOffsets = new Vector2[octaves];

        float MaxPossibleHeight = 0;

        float Amplitude = 1;
        float Frequency = 1;
        float NoiseHeight = 0;

        for (int i = 0; i < octaves; i++)
        {
            float offsetX = prng.Next(-100000, 100000) + Offset.x;
            float offsetY = prng.Next(-100000, 100000) - Offset.y;

            OctaveOffsets[i] = new Vector2(offsetX, offsetY);

            MaxPossibleHeight += Amplitude;
            Amplitude *= persistence;
        }

        if (scale <= 0)
        {
            scale = 0.0001f;
        }

        float HalfWidth = mapWidth / 2f;
        float HalfHeight = mapHeight / 2f;

        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                Amplitude = 1;
                Frequency = 1;
                NoiseHeight = 0;

                for (int i = 0; i < octaves; i++)
                {
                    float sampleX = (x - HalfWidth + OctaveOffsets[i].x) / scale * Frequency;
                    float sampleY = (y - HalfHeight + OctaveOffsets[i].y) / scale * Frequency;

                    float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2 - 1;

                    NoiseHeight += perlinValue * Amplitude;

                    Amplitude *= persistence;
                    Frequency *= lacunarity;
                }

                noiseMap[x, y] = NoiseHeight;
            }
        }

        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                float NormalisedHeight = (noiseMap[x, y] + 1) / (2f * MaxPossibleHeight / 1.5f);
                noiseMap[x, y] = NormalisedHeight;
            }
        }

        return noiseMap;
    }
}
