using UnityEngine;

public class BezierMovement : MonoBehaviour
{
    public Transform p0;
    public Transform p1;
    public Transform p2;
    public Transform p3;

    public float speed = 0.4f;

    private float progress = 0f;

    void Update()
    {
        if (p0 == null || p1 == null ||
            p2 == null || p3 == null)
            return;

        progress += Time.deltaTime * speed;

        float t = Mathf.PingPong(progress, 1f);
        float u = 1f - t;

        transform.position =
            u * u * u * p0.position +
            3f * u * u * t * p1.position +
            3f * u * t * t * p2.position +
            t * t * t * p3.position;
    }
}
