using UnityEngine;
using UnityEngine.InputSystem;

public class ProductSelection : MonoBehaviour
{
    private Transform selectedProduct;

    void Update()
    {
        if (StudioUIManager.IsMenuOpen) return;
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Mouse.current.position.ReadValue());

            if (selectedProduct != null)
            {
                selectedProduct.localScale = Vector3.one;
                selectedProduct = null;
            }

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                ProductRotation product =
                    hit.collider.GetComponentInParent<ProductRotation>();

                if (product != null)
                {
                    selectedProduct = product.transform;
                    selectedProduct.localScale = Vector3.one * 1.15f;
                }
            }
        }

        if (Keyboard.current != null &&
            Keyboard.current.cKey.wasPressedThisFrame &&
            selectedProduct != null)
        {
            ProductColor productColor =
                selectedProduct.GetComponent<ProductColor>();

            if (productColor != null)
            {
                productColor.ChangeColor();
            }
        }
    }
}
