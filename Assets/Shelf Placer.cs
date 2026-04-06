using UnityEngine;

public class ShelfPlacer : MonoBehaviour
{
    private bool isPlacing = true;
    private Renderer shelfRenderer;

    void Start()
    {
        shelfRenderer = GetComponentInChildren<Renderer>();

        SetShelfAlpha(0.5f);
    }

    void Update()
    {
        if (isPlacing)
        {
            MoveWithMouse();

            if (Input.GetMouseButtonDown(0))
                PlaceShelf();
        }
    }

    void MoveWithMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            transform.position = hit.point;
        }
    }

    void PlaceShelf()
    {
        isPlacing = false;
        SetShelfAlpha(1f);
        Destroy(this); 
    }

    void SetShelfAlpha(float alpha)
    {
        if (shelfRenderer == null) return;
        foreach (var mat in shelfRenderer.materials)
        {
            Color c = mat.color;
            c.a = alpha;
            mat.color = c;
            mat.SetFloat("_Surface", 1); 
            mat.renderQueue = 3000;
        }
    }
}