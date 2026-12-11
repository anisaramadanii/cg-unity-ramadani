using UnityEngine;

public class ProceduralChecker : MonoBehaviour
{
    public int textureSize = 256;
    public int checkerSize = 32;

    void Start()
    {
        Texture2D texture = new Texture2D(
            textureSize, textureSize);

        Color pink = new Color(0.92f, 0.77f, 0.81f);
        Color beige = new Color(0.98f, 0.97f, 0.94f);

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                bool checker =
                    (x / checkerSize + y / checkerSize) % 2 == 0;

                texture.SetPixel(x, y,
                    checker ? pink : beige);
            }
        }

        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.Apply();

        GetComponent<Renderer>().material.SetTexture(
            "_BaseMap", texture);
    }
}
