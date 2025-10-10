using UnityEngine;
using static Globals;

public class Thermal : MonoBehaviour
{
    public float Radius;
    public float Height;
    public float CoreStrength;
    public float EdgeStrength;

    public Vector2 Chunk;

    private void Update()
    {
        
    }

    public void UpdateChunk()
    {
        Chunk = new Vector2((int)(transform.position.x / 200), (int)(transform.position.z / 200));
    }
}
