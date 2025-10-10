using UnityEngine;
using System.Collections.Generic;

public class EndlessTerrain : MonoBehaviour
{
    const float ViewerMoveThresholdForUpdate = 1000f;
    const float SqrViewerMoveThresholdForUpdate = ViewerMoveThresholdForUpdate * ViewerMoveThresholdForUpdate;

    public static float MaxViewDistance = 20000;
    public LODInfo[] detailLevel;

    public Transform Viewer;
    public TerrainGeneration Generator;

    public Material MapMaterial;

    public static Vector2 ViewerPosition;
    Vector2 OldViewerPosition;
    int ChunkSize;
    int ChunksVisibleInViewDistance;

    Dictionary<Vector2, TerrainChunk> TerrainChunkDict = new Dictionary<Vector2, TerrainChunk>();
    static List<TerrainChunk> TerrainChunksVisibleLastUpdate = new List<TerrainChunk>();

    private void Start()
    {
        MaxViewDistance = detailLevel[detailLevel.Length - 1].VisibleDistanceThreshold;
        ChunkSize = Generator.MapChunkSize - 1;
        ChunksVisibleInViewDistance = Mathf.RoundToInt(MaxViewDistance / ChunkSize);

        UpdateVisibleChunks();
    }

    private void Update()
    {
        ViewerPosition = new Vector2(Viewer.position.x, Viewer.position.z);

        if ((OldViewerPosition - ViewerPosition).sqrMagnitude > SqrViewerMoveThresholdForUpdate)
        {
            UpdateVisibleChunks();

            OldViewerPosition = ViewerPosition;
        }
    }

    void UpdateVisibleChunks()
    {
        for (int i = 0; i < TerrainChunksVisibleLastUpdate.Count; i++)
        {
            TerrainChunksVisibleLastUpdate[i].SetVisible(false);
        }

        TerrainChunksVisibleLastUpdate.Clear();

        int CurrentChunkCoordX = Mathf.RoundToInt(ViewerPosition.x / ChunkSize);
        int CurrentChunkCoordY = Mathf.RoundToInt(ViewerPosition.y / ChunkSize);

        for (int yOffset = -ChunksVisibleInViewDistance; yOffset <= ChunksVisibleInViewDistance; yOffset++)
        {
            for (int xOffset = -ChunksVisibleInViewDistance; xOffset <= ChunksVisibleInViewDistance; xOffset++)
            {
                Vector2 ViewedChunkCoord = new Vector2(CurrentChunkCoordX + xOffset, CurrentChunkCoordY + yOffset);

                if (TerrainChunkDict.ContainsKey(ViewedChunkCoord))
                {
                    TerrainChunkDict[ViewedChunkCoord].UpdateChunk();
                } else
                {
                    TerrainChunkDict.Add(ViewedChunkCoord, new TerrainChunk(ViewedChunkCoord, ChunkSize, detailLevel, Generator, MapMaterial));  
                }
            }
        }
    }
    public class TerrainChunk
    {
        GameObject meshObject;
        Vector2 Position;
        Bounds bounds;

        MeshRenderer MeshRenderer;
        MeshFilter MeshFilter;
        MeshCollider MeshCollider;

        TerrainGeneration Generator;

        LODInfo[] detailLevels;
        LODMesh[] lodMeshes;

        float[,] Heightmap;
        bool HeightmapRecieved;

        int PreviousLODIndex = -1;

        public TerrainChunk(Vector2 Coord, int Size, LODInfo[] detailLevels, TerrainGeneration Generator, Material material)
        {
            this.detailLevels = detailLevels;

            Position = Coord * Size;

            Vector3 PositionV3 = new Vector3(Position.x, 0, Position.y);
            bounds = new Bounds(Position, Vector2.one * Size);

            meshObject = new GameObject("Terrain Chunk");
            meshObject.layer = LayerMask.NameToLayer("Terrain");
            meshObject.transform.parent = Generator.transform;
            meshObject.transform.localScale = Vector3.one;
            MeshRenderer = meshObject.AddComponent<MeshRenderer>();
            MeshRenderer.sharedMaterial = material;
            MeshCollider = meshObject.AddComponent<MeshCollider>();
            MeshFilter = meshObject.AddComponent<MeshFilter>();
            meshObject.transform.position = PositionV3;
            SetVisible(false);
            this.Generator = Generator;

            lodMeshes = new LODMesh[detailLevels.Length];

            for (int i = 0; i < detailLevels.Length; i++)
            {
                lodMeshes[i] = new LODMesh(detailLevels[i].LOD, Generator, UpdateChunk);
            }

            Generator.RequestHeightmap(Position / 25f, OnHeightmapRecieved);
        }

        void OnHeightmapRecieved(float[,] Heightmap)
        {
            this.Heightmap = Heightmap;
            this.HeightmapRecieved = true;

            UpdateChunk();
        }

        void OnMeshDataRecieved(MeshData meshData)
        {
            MeshFilter.mesh = meshData.CreateMesh();
        }

        public bool IsVisible()
        {
            return meshObject.activeSelf;
        }

        public void SetVisible(bool Visible)
        {
            meshObject.SetActive(Visible);
        }

        public void UpdateChunk()
        {
            if (!HeightmapRecieved) return;

            float ViewerDistanceFromNearestEdge = Mathf.Sqrt(bounds.SqrDistance(ViewerPosition));
            bool Visible = ViewerDistanceFromNearestEdge <= MaxViewDistance;

            if (Visible)
            {
                int LODIndex = 0; 

                for (int i = 0; i < detailLevels.Length - 1; i++)
                {
                    if (ViewerDistanceFromNearestEdge > detailLevels[i].VisibleDistanceThreshold)
                    {
                        LODIndex = i + 1;
                    } else
                    {
                        break;
                    }
                }

                if (LODIndex != PreviousLODIndex)
                {
                    LODMesh lodMesh = lodMeshes[LODIndex];

                    if (lodMesh.hasMesh)
                    {
                        MeshFilter.mesh = lodMesh.mesh;
                        MeshCollider.sharedMesh = lodMesh.mesh;
                        PreviousLODIndex = LODIndex;
                    } else if (!lodMesh.hasRequestedMesh)
                    {
                        lodMesh.RequestMesh(Heightmap);
                    }
                }

                TerrainChunksVisibleLastUpdate.Add(this);
            }

            SetVisible(Visible);
        }
    }

    class LODMesh
    {
        public Mesh mesh;
        public bool hasRequestedMesh;
        public bool hasMesh;
        int LOD;

        System.Action updateCallback;

        TerrainGeneration Generator;

        public LODMesh(int LOD, TerrainGeneration Generator, System.Action updateCallback)
        {
            this.LOD = LOD;
            this.Generator = Generator;
            this.updateCallback = updateCallback;
        }

        void OnMeshDataRecieved(MeshData meshData)
        {
            mesh = meshData.CreateMesh();
            hasMesh = true;

            updateCallback();
        }

        public void RequestMesh(float[,] Heightmap)
        {
            hasRequestedMesh = true;

            Generator.RequestMeshData(Heightmap, LOD, OnMeshDataRecieved);
        }
    }

    [System.Serializable]
    public struct LODInfo
    {
        public int LOD;
        public float VisibleDistanceThreshold;
    }
}
