
using UnityEngine;
using UnityEngine.InputSystem;

public class PowderPhysics : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        if (StudioUIManager.IsMenuOpen) return;
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            rb.isKinematic = true;

            rb.position = startPosition;
            rb.rotation = startRotation;

            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.AddForce(Vector3.up * 0.6f, ForceMode.Impulse);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "PowderTray")
        {
            Debug.Log("Powder compact collided with the tray!");
        }
    }
}
