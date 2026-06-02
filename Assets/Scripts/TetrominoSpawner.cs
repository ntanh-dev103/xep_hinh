using UnityEngine;
using UnityEngine.UI;

public class TetrominoSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject blockPrefab;

    [Header("Spawn Settings")]
    public Vector3 spawnPosition = new Vector3(0f, 8f, 0f);

    [Header("Next Piece UI")]
    public RectTransform nextPreviewRoot;

    [Header("Hold Piece UI")]
    public RectTransform holdPreviewRoot;

    [Header("Preview Settings")]
    public float previewBlockSize = 32f;

    private TetrominoShape[] shapes;
    private TetrominoShape nextShape;
    private TetrominoShape holdShape;

    private Tetromino currentTetromino;
    private bool hasHoldShape;
    private bool canHold = true;

    private void Awake()
    {
        CreateTetrominoShapes();
    }

    private void Start()
    {
        nextShape = GetRandomShape();
        SpawnRandomTetromino();
        UpdateHoldPreview();
    }

    private void CreateTetrominoShapes()
    {
        shapes = new TetrominoShape[]
        {
            new TetrominoShape
            {
                type = TetrominoType.I,
                color = Color.cyan,
                cells = new Vector2Int[]
                {
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0),
                    new Vector2Int(2, 0)
                }
            },

            new TetrominoShape
            {
                type = TetrominoType.O,
                color = Color.yellow,
                cells = new Vector2Int[]
                {
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1)
                }
            },

            new TetrominoShape
            {
                type = TetrominoType.T,
                color = new Color(0.65f, 0f, 1f, 1f),
                cells = new Vector2Int[]
                {
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0),
                    new Vector2Int(0, 1)
                }
            },

            new TetrominoShape
            {
                type = TetrominoType.S,
                color = Color.green,
                cells = new Vector2Int[]
                {
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0),
                    new Vector2Int(-1, 1),
                    new Vector2Int(0, 1)
                }
            },

            new TetrominoShape
            {
                type = TetrominoType.Z,
                color = Color.red,
                cells = new Vector2Int[]
                {
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1)
                }
            },

            new TetrominoShape
            {
                type = TetrominoType.J,
                color = Color.blue,
                cells = new Vector2Int[]
                {
                    new Vector2Int(-1, 1),
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0)
                }
            },

            new TetrominoShape
            {
                type = TetrominoType.L,
                color = new Color(1f, 0.5f, 0f, 1f),
                cells = new Vector2Int[]
                {
                    new Vector2Int(1, 1),
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0)
                }
            }
        };
    }

    private TetrominoShape GetRandomShape()
    {
        int randomIndex = Random.Range(0, shapes.Length);
        return shapes[randomIndex];
    }

    private TetrominoShape GetShapeByType(TetrominoType type)
    {
        foreach (TetrominoShape shape in shapes)
        {
            if (shape.type == type)
            {
                return shape;
            }
        }

        return shapes[0];
    }

    public void SpawnRandomTetromino()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            return;
        }

        if (blockPrefab == null)
        {
            Debug.LogError("Bạn chưa gán BlockPrefab vào TetrominoSpawner.");
            return;
        }

        TetrominoShape currentShape = nextShape;
        nextShape = GetRandomShape();

        SpawnTetromino(currentShape);
        UpdateNextPreview();

        canHold = true;
    }

    private void SpawnTetromino(TetrominoShape shape)
    {
        GameObject tetrominoObject = new GameObject($"Tetromino_{shape.type}");

        if (TetrisBoard.Instance != null)
        {
            tetrominoObject.transform.position = TetrisBoard.Instance.GetSpawnWorldPosition();
        }
        else
        {
            tetrominoObject.transform.position = spawnPosition;
        }

        currentTetromino = tetrominoObject.AddComponent<Tetromino>();
        currentTetromino.Init(shape.type, shape.cells, shape.color, blockPrefab);

        if (TetrisBoard.Instance != null)
        {
            bool canSpawn = TetrisBoard.Instance.IsValidPosition(
                currentTetromino,
                tetrominoObject.transform.position,
                currentTetromino.cells
            );

            if (!canSpawn)
            {
                Destroy(tetrominoObject);

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }
        }
    }

    public void HoldCurrentTetromino()
    {
        if (!canHold)
        {
            return;
        }

        if (currentTetromino == null)
        {
            return;
        }

        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.isGameOver || GameManager.Instance.isPaused)
            {
                return;
            }
        }

        canHold = false;

        TetrominoShape currentShape = GetShapeByType(currentTetromino.type);
        Destroy(currentTetromino.gameObject);

        if (!hasHoldShape)
        {
            holdShape = currentShape;
            hasHoldShape = true;

            TetrominoShape shapeToSpawn = nextShape;
            nextShape = GetRandomShape();

            SpawnTetromino(shapeToSpawn);
            UpdateNextPreview();
        }
        else
        {
            TetrominoShape shapeToSpawn = holdShape;
            holdShape = currentShape;

            SpawnTetromino(shapeToSpawn);
        }

        UpdateHoldPreview();
    }

    private void UpdateNextPreview()
    {
        DrawPreview(nextPreviewRoot, nextShape);
    }

    private void UpdateHoldPreview()
    {
        if (!hasHoldShape)
        {
            ClearPreview(holdPreviewRoot);
            return;
        }

        DrawPreview(holdPreviewRoot, holdShape);
    }

    private void DrawPreview(RectTransform previewRoot, TetrominoShape shape)
    {
        if (previewRoot == null)
        {
            return;
        }

        ClearPreview(previewRoot);

        Vector2 centerOffset = GetShapeCenterOffset(shape.cells);

        foreach (Vector2Int cell in shape.cells)
        {
            GameObject previewBlock = new GameObject($"PreviewBlock_{shape.type}");
            previewBlock.transform.SetParent(previewRoot, false);

            RectTransform rectTransform = previewBlock.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(previewBlockSize, previewBlockSize);

            Vector2 position = new Vector2(
                cell.x * previewBlockSize,
                cell.y * previewBlockSize
            );

            rectTransform.anchoredPosition = position - centerOffset;

            Image image = previewBlock.AddComponent<Image>();
            image.color = shape.color;
        }
    }

    private void ClearPreview(RectTransform previewRoot)
    {
        if (previewRoot == null)
        {
            return;
        }

        for (int i = previewRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(previewRoot.GetChild(i).gameObject);
        }
    }

    private Vector2 GetShapeCenterOffset(Vector2Int[] cells)
    {
        int minX = cells[0].x;
        int maxX = cells[0].x;
        int minY = cells[0].y;
        int maxY = cells[0].y;

        foreach (Vector2Int cell in cells)
        {
            if (cell.x < minX) minX = cell.x;
            if (cell.x > maxX) maxX = cell.x;
            if (cell.y < minY) minY = cell.y;
            if (cell.y > maxY) maxY = cell.y;
        }

        float centerX = (minX + maxX) * 0.5f * previewBlockSize;
        float centerY = (minY + maxY) * 0.5f * previewBlockSize;

        return new Vector2(centerX, centerY);
    }
}