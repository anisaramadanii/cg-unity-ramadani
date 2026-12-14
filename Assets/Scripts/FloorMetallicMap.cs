
using UnityEngine;

public class FloorMetallicMap : MonoBehaviour
{
    public Material floorMaterial;

    void Start()
    {
        int size = 256;
        int tileSize = 64;

        Texture2D metallicMap = new Texture2D(
            size, size, TextureFormat.RGBA32, true, true);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool grout = x % tileSize < 2 ||
                             y % tileSize < 2;

                float metallic = 0f;
                float smoothness = grout ? 0.1f : 0.6f;

                metallicMap.SetPixel(x, y,
                    new Color(metallic, 0f, 0f, smoothness));
            }
        }

        metallicMap.wrapMode = TextureWrapMode.Repeat;
        metallicMap.Apply();

        floorMaterial.SetTexture("_MetallicGlossMap", metallicMap);
        floorMaterial.SetFloat("_Smoothness", 1f);
        floorMaterial.EnableKeyword("_METALLICSPECGLOSSMAP");
    }
}
