using UnityEngine;

public class IngredientDrag2D : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 offset;
    private float objectZ;
    private bool isDragging;

    void Start()
    {
        mainCamera = Camera.main;
        objectZ = transform.position.z;
    }

    void OnMouseDown()
    {
        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = objectZ;

        offset = transform.position - mousePosition;
        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = objectZ;

        transform.position = mousePosition + offset;
    }

    void OnMouseUp()
    {
        isDragging = false;

        FoodAssembly2D assembly =
            FindObjectOfType<FoodAssembly2D>();

        if (assembly != null)
        {
            assembly.TryCombine();
        }
    }
}
