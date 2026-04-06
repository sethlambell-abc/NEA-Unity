using UnityEngine;

public class StoreTest : MonoBehaviour
{
    [Header("Item Data")]
    public ItemData appleData;
    public ContainerData boxData;

    [Header("Apple Layout Settings")]
    [Tooltip("How many apples per row (X-axis) inside the box")]
    public int applesPerRow = 2;

    [Tooltip("Spacing between apples inside the box")]
    public float appleSpacing = 0.2f;

    [Tooltip("Vertical starting height of apples inside the box")]
    public float appleStartY = 0.05f;

    [Tooltip("Offset to move all apples together (X=left/right, Y=up/down, Z=forward/back)")]
    public Vector3 appleOffset = new Vector3(-0.05f, -0.05f, 0f);

    private void Start()
    {

        if (boxData.modelPrefab == null || appleData.modelPrefab == null)
        {
            Debug.LogError("Missing prefab references on StoreTest!");
            return;
        }

        GameObject boxGO = Instantiate(boxData.modelPrefab, new Vector3(0, 0.5f, 0), Quaternion.identity);

        BoxCollider boxCollider = boxGO.GetComponent<BoxCollider>();
        if (boxCollider != null)
        {
            float bottomOffset = boxCollider.bounds.extents.y;
            boxGO.transform.position = new Vector3(0, bottomOffset, 0);
        }

        int totalApples = 8;
        int totalRows = Mathf.CeilToInt((float)totalApples / applesPerRow);

        for (int i = 0; i < totalApples; i++)
        {
            int row = i / applesPerRow;
            int col = i % applesPerRow;

            GameObject appleGO = Instantiate(appleData.modelPrefab, boxGO.transform);

            float xOffset = (-(applesPerRow - 1) * appleSpacing) / 2;
            float zOffset = (-(totalRows - 1) * appleSpacing) / 2;

            appleGO.transform.localPosition = new Vector3(
                xOffset + col * appleSpacing,
                appleStartY,
                zOffset + row * appleSpacing
            ) + appleOffset;

            appleGO.transform.localRotation = Quaternion.identity;

            Rigidbody rb = appleGO.GetComponent<Rigidbody>();
            if (rb != null)
                rb.isKinematic = true;
        }

        Debug.Log("Box and Apples Spawned Successfully!");
    }
}