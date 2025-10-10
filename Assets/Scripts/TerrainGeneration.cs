using UnityEngine;
using System.Collections.Generic;
using System;
using System.Threading;

public class TerrainGeneration : MonoBehaviour
{
    public Vector2 MapSize;
    public float NoiseScale;

    public int MapChunkSize;

    [Range(0,1)]
    public float Persistence;
    public float Lacunarity;
    public int Octaves;

    public float MeshHeightMultiplier;
    public AnimationCurve MeshHeightCurve;

    public MeshFilter MeshFilter;
    public MeshRenderer MeshRenderer;
    public MeshCollider MeshCollider;

    public int Seed;
    public Vector2 Offset;

    public Material MeshMaterial;

    Queue<MapThreadInfo<float[,]>> HeightmapThreadInfoQueue = new Queue<MapThreadInfo<float[,]>>();
    Queue<MapThreadInfo<MeshData>> MeshDataThreadInfoQueue = new Queue<MapThreadInfo<MeshData>>();

    float[,] GenerateHeightmap(Vector2 Centre)
    {
        int MapWidth = (int)MapSize.x;
        int MapHeight = (int)MapSize.y;

        float[,] NoiseMap = Noise.GenerateNoiseMap(MapWidth, MapHeight, Seed, NoiseScale, Octaves, Persistence, Lacunarity, Centre + Offset);

        return NoiseMap;
    }

    public void RequestHeightmap(Vector2 centre, Action<float[,]> callback)
    {
        ThreadStart threadStart = delegate
        {
            HeightmapThread(centre, callback);
        };

        new Thread(threadStart).Start();
    }

    void HeightmapThread(Vector2 centre, Action<float[,]> callback)
    {
        float[,] Heightmap = GenerateHeightmap(centre);
        lock (HeightmapThreadInfoQueue)
        {
            HeightmapThreadInfoQueue.Enqueue(new MapThreadInfo<float[,]>(callback, Heightmap));
        }
    }

    public void RequestMeshData(float[,] Heightmap, int LOD, Action<MeshData> callback)
    {
        ThreadStart threadStart = delegate {
            MeshDataThread(Heightmap, LOD, callback);
        };
        new Thread(threadStart).Start();
    }

    void MeshDataThread(float[,] Heightmap, int LOD, Action<MeshData> callback)
    {
        MeshData meshData = MeshGenerator.GenerateTerrainMesh(Heightmap, MeshHeightMultiplier, MeshHeightCurve, LOD);
        lock (MeshDataThreadInfoQueue)
        {
            MeshDataThreadInfoQueue.Enqueue(new MapThreadInfo<MeshData>(callback, meshData));
        }
    }

    private void Update()
    {
        if (HeightmapThreadInfoQueue.Count > 0)
        {
            for (int i = 0; i < HeightmapThreadInfoQueue.Count; i++)
            {
                MapThreadInfo<float[,]> ThreadInfo = HeightmapThreadInfoQueue.Dequeue();
                ThreadInfo.callback(ThreadInfo.Parameter);
            }
        }

        if (MeshDataThreadInfoQueue.Count > 0)
        {
            for (int i = 0; i < MeshDataThreadInfoQueue.Count; i++)
            {
                MapThreadInfo<MeshData> ThreadInfo = MeshDataThreadInfoQueue.Dequeue();
                ThreadInfo.callback(ThreadInfo.Parameter);
            }
        }
    }

    public void DrawMesh(MeshData MeshData)
    {

        MeshFilter.sharedMesh = MeshData.CreateMesh();
        MeshRenderer.sharedMaterial = MeshMaterial;
        MeshCollider.sharedMesh = MeshFilter.sharedMesh;
    }

    struct MapThreadInfo<T>
    {
        public readonly Action<T> callback;
        public readonly T Parameter;

        public MapThreadInfo (Action<T> callback, T Parameter)
        {
            this.callback = callback;
            this.Parameter = Parameter;
        }
    }
}