
using UnityEngine;

public class OrbTransformation : MonoBehaviour
{
    public float rotationSpeed = 60f;
    public float scaleSpeed = 2f;
    public float scaleAmount = 0.2f;

    private Vector3 originalScale;
    private float elapsedTime;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        Quaternion targetRotation = Quaternion.Euler(
            0f, elapsedTime * rotationSpeed, 0f);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * 5f);

        float scale = 1f + Mathf.Sin(
            elapsedTime * scaleSpeed) * scaleAmount;

        transform.localScale = originalScale * scale;
    }
}
