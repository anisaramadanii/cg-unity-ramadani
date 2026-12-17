using UnityEngine;
using UnityEngine.InputSystem;

public class CameraProjection : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        mainCamera.orthographicSize = 3f;
    }

    void Update()
    {
        if (StudioUIManager.IsMenuOpen) return;
        if (Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            mainCamera.orthographic = !mainCamera.orthographic;
        }
    }
}
