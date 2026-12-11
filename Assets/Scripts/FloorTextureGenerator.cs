using UnityEngine;

public class FloorTextureGenerator : MonoBehaviour
{
    public Material floorMaterial;

    public int textureSize = 256;
    public int tileSize = 64;

    void Start()
    {
        if (floorMaterial == null)
            return;

        Texture2D texture = new Texture2D(
            textureSize, textureSize);

        Color tileColor = new Color(0.90f, 0.85f, 0.78f);
        Color groutColor = new Color(0.72f, 0.68f, 0.63f);

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                bool grout = x % tileSize < 2 ||
                             y % tileSize < 2;

                texture.SetPixel(x, y,
                    grout ? groutColor : tileColor);
            }
        }

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.Apply();

        floorMaterial.SetTexture("_BaseMap", texture);
        floorMaterial.SetTextureScale(
            "_BaseMap", new Vector2(2f, 2f));
    }
}
