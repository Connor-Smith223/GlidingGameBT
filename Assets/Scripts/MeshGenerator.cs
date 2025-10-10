using UnityEngine;

public static class MeshGenerator
{
    public static MeshData GenerateTerrainMesh(float[,] HeightMap, float HeightMultiplier, AnimationCurve HeightCurve, int LevelOfDetail)
    {
        AnimationCurve NewHeightCurve = new AnimationCurve(HeightCurve.keys);

        int Width = HeightMap.GetLength(0);
        int Height = HeightMap.GetLength(1);

        float TopLeftX = (Width - 1) / -2f;
        float TopLeftZ = (Height - 1) / 2f;

        int SimplificationIncrement = (LevelOfDetail == 0) ? 1 : LevelOfDetail * 2;
        int VertsPerLine = (Width - 1) / SimplificationIncrement + 1;

        MeshData MeshData = new MeshData(VertsPerLine, VertsPerLine);
        int VertexIndex = 0;

        for (int y = 0; y < Height; y += SimplificationIncrement)
        {
            for (int x = 0; x < Width; x += SimplificationIncrement)
            {
                MeshData.Vertices[VertexIndex] = new Vector3(TopLeftX + x, HeightMap[x, y] * HeightMultiplier * NewHeightCurve.Evaluate(HeightMap[x, y]), TopLeftZ - y);
                MeshData.UVs[VertexIndex] = new Vector2(x / (float)Width, y / (float)Height);

                if (x < Width - 1 && y < Height - 1)
                {
                    MeshData.AddTriangle(VertexIndex, VertexIndex + VertsPerLine + 1, VertexIndex + VertsPerLine);
                    MeshData.AddTriangle(VertexIndex + VertsPerLine + 1, VertexIndex, VertexIndex + 1);
                }

                VertexIndex++;
            }
        }

        return MeshData;
    }
}

public class MeshData
{
    public Vector3[] Vertices;
    public int[] Triangles;
    public Vector2[] UVs;

    int TriangleIndex;

    public MeshData(int Width, int Height)
    {
        Vertices = new Vector3[Width * Height];
        UVs = new Vector2[Width * Height];
        Triangles = new int[(Width - 1) * (Height - 1) * 6];
    }

    public void AddTriangle(int a, int b, int c)
    {
        Triangles[TriangleIndex] = a;
        Triangles[TriangleIndex + 1] = b;
        Triangles[TriangleIndex + 2] = c;

        TriangleIndex += 3;
    }

    public Mesh CreateMesh()
    {
        Mesh Mesh = new Mesh();
        Mesh.vertices = Vertices;
        Mesh.uv = UVs;
        Mesh.triangles = Triangles;
        Mesh.RecalculateNormals();
        return Mesh;
    }
}
