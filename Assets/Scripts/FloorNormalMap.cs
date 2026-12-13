using UnityEngine;

public class FloorNormalMap : MonoBehaviour
{
    public Material floorMaterial;

    void Start()
    {
        int size = 256;
        int tileSize = 64;

        Texture2D normalMap = new Texture2D(
            size, size, TextureFormat.RGBA32, true, true);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector3 normal = Vector3.forward;

                if (x % tileSize == 0)
                    normal = new Vector3(-0.6f, 0, 1);

                else if (x % tileSize == 1)
                    normal = new Vector3(0.6f, 0, 1);

                else if (y % tileSize == 0)
                    normal = new Vector3(0, -0.6f, 1);

                else if (y % tileSize == 1)
                    normal = new Vector3(0, 0.6f, 1);

                normal.Normalize();

                Color color = new Color(
                    normal.x * 0.5f + 0.5f,
                    normal.y * 0.5f + 0.5f,
                    normal.z * 0.5f + 0.5f,
                    1f);

                normalMap.SetPixel(x, y, color);
            }
        }

        normalMap.wrapMode = TextureWrapMode.Repeat;
        normalMap.Apply();

        floorMaterial.SetTexture("_BumpMap", normalMap);
        floorMaterial.SetFloat("_BumpScale", 1f);
        floorMaterial.EnableKeyword("_NORMALMAP");
    }
}
