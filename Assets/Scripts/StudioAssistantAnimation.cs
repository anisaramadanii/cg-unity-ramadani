
using UnityEngine;
using UnityEngine.InputSystem;

public class StudioAssistantAnimation : MonoBehaviour
{
    private Animator animator;
    private float targetSpeed = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (StudioUIManager.IsMenuOpen) return;
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            targetSpeed = 0f;

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            targetSpeed = 0.5f;

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            targetSpeed = 1f;

        animator.SetFloat(
            "Speed",
            targetSpeed,
            0.2f,
            Time.deltaTime
        );
    }
}
