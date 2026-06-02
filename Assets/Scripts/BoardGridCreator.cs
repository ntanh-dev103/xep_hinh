using UnityEngine;

public class BoardGridCreator : MonoBehaviour
{
    [Header("Board Size")]
    public int width = 10;
    public int height = 20;

    [Header("Cell Settings")]
    public GameObject cellPrefab;
    public float cellSize = 1f;

    [Header("Visual Settings")]
    public Color cellColor = new Color(0.08f, 0.12f, 0.20f, 1f);
    public Color borderColor = new Color(0.65f, 0.85f, 1f, 1f);

    private void Start()
    {
        ClearOldGrid();
        CreateGrid();
        CreateBorder();
    }

    private void ClearOldGrid()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    private void CreateGrid()
    {
        if (cellPrefab == null)
        {
            Debug.LogError("Chưa gán CellPrefab vào BoardGridCreator.");
            return;
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 localPosition = GetCenteredLocalPosition(x, y);

                GameObject cell = Instantiate(cellPrefab, transform);
                cell.name = $"Cell_{x}_{y}";
                cell.transform.localPosition = localPosition;
                cell.transform.localRotation = Quaternion.identity;
                cell.transform.localScale = Vector3.one * 0.95f;

                SpriteRenderer sr = cell.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.color = cellColor;
                    sr.sortingOrder = -10;
                }
            }
        }
    }

    private Vector3 GetCenteredLocalPosition(int x, int y)
    {
        float startX = -width / 2f + 0.5f;
        float startY = -height / 2f + 0.5f;

        return new Vector3(
            startX + x * cellSize,
            startY + y * cellSize,
            0f
        );
    }

    private void CreateBorder()
    {
        float boardWidth = width * cellSize;
        float boardHeight = height * cellSize;
        float thickness = 0.08f;

        CreateBorderLine(
            "LeftBorder",
            new Vector3(-boardWidth / 2f - thickness / 2f, 0f, 0f),
            new Vector3(thickness, boardHeight, 1f)
        );

        CreateBorderLine(
            "RightBorder",
            new Vector3(boardWidth / 2f + thickness / 2f, 0f, 0f),
            new Vector3(thickness, boardHeight, 1f)
        );

        CreateBorderLine(
            "BottomBorder",
            new Vector3(0f, -boardHeight / 2f - thickness / 2f, 0f),
            new Vector3(boardWidth + thickness * 2f, thickness, 1f)
        );

        CreateBorderLine(
            "TopBorder",
            new Vector3(0f, boardHeight / 2f + thickness / 2f, 0f),
            new Vector3(boardWidth + thickness * 2f, thickness, 1f)
        );
    }

    private void CreateBorderLine(string objectName, Vector3 localPosition, Vector3 localScale)
    {
        GameObject border = GameObject.CreatePrimitive(PrimitiveType.Cube);
        border.name = objectName;
        border.transform.SetParent(transform);
        border.transform.localPosition = localPosition;
        border.transform.localRotation = Quaternion.identity;
        border.transform.localScale = localScale;

        Renderer renderer = border.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = borderColor;
            renderer.sortingOrder = -5;
        }
    }
}