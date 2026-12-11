using UnityEngine;

public class AnimatedUV : MonoBehaviour
{
    public float speed = 0.2f;

    private Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;

        Texture2D texture = new Texture2D(128, 128);

        Color gold = new Color(0.79f, 0.64f, 0.36f);
        Color lightGold = new Color(1f, 0.9f, 0.65f);

        for (int y = 0; y < 128; y++)
        {
            for (int x = 0; x < 128; x++)
            {
                Color color = x % 32 < 16
                    ? gold : lightGold;

                texture.SetPixel(x, y, color);
            }
        }

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.Apply();

        mat.SetTexture("_BaseMap", texture);
    }

    void Update()
    {
        float offset = Time.time * speed;

        mat.SetTextureOffset("_BaseMap",
            new Vector2(offset, 0f));
    }
}
