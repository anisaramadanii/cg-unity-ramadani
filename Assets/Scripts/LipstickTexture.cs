
using UnityEngine;

public class LipstickTexture : MonoBehaviour
{
    public Material lipstickMaterial;

    void Start()
    {
        int size = 256;

        Texture2D texture = new Texture2D(size, size);

        Color black = new Color(0.08f, 0.08f, 0.08f);
        Color gold = new Color(0.79f, 0.64f, 0.36f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool stripe = x % 64 < 4;

                texture.SetPixel(x, y,
                    stripe ? gold : black);
            }
        }

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        lipstickMaterial.SetTexture("_BaseMap", texture);
        lipstickMaterial.SetColor("_BaseColor", Color.white);
    }
}
