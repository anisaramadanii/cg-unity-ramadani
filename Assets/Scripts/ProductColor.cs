using UnityEngine;

public class ProductColor : MonoBehaviour
{
    public Renderer targetRenderer;

    private int colorIndex = 0;

    private Color[] colors =
    {
        new Color(0.71f, 0.18f, 0.31f),
        new Color(0.91f, 0.71f, 0.78f),
        new Color(0.65f, 0.11f, 0.19f),
        new Color(0.71f, 0.54f, 0.80f)
    };

    public void ChangeColor()
    {
        if (targetRenderer == null)
            return;

        targetRenderer.material.color = colors[colorIndex];

        colorIndex = (colorIndex + 1) % colors.Length;
    }
}
