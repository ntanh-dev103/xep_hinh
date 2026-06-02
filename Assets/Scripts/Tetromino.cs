using UnityEngine;

public class Tetromino : MonoBehaviour
{
    [Header("Tetromino Data")]
    public TetrominoType type;
    public Vector2Int[] cells;

    [Header("Visual")]
    public GameObject blockPrefab;
    public Color blockColor = Color.cyan;

    [Header("Fall Settings")]
    public float fallTime = 0.8f;

    private Transform[] blocks;
    private float fallTimer;
    private bool isStopped;

    public void Init(TetrominoType newType, Vector2Int[] newCells, Color newColor, GameObject prefab)
    {
        type = newType;
        cells = newCells;
        blockColor = newColor;
        blockPrefab = prefab;

        CreateVisualBlocks();
    }

    private void Update()
    {
        if (isStopped)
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

        HandleKeyboardInput();
        HandleAutoFall();
    }

    private void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            MoveLeft();
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            MoveRight();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            SoftDrop();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            Rotate();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            HardDrop();
        }
    }

    private void HandleAutoFall()
    {
        fallTimer += Time.deltaTime;

        float currentFallTime = fallTime;

        if (GameManager.Instance != null)
        {
            currentFallTime = Mathf.Max(0.15f, fallTime - (GameManager.Instance.level - 1) * 0.08f);
        }

        if (fallTimer >= currentFallTime)
        {
            fallTimer = 0f;
            SoftDrop(false);
        }
    }

    private void CreateVisualBlocks()
    {
        if (blockPrefab == null)
        {
            Debug.LogError("Tetromino chưa có BlockPrefab.");
            return;
        }

        blocks = new Transform[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            GameObject block = Instantiate(blockPrefab, transform);
            block.name = $"Block_{i}";

            block.transform.localPosition = new Vector3(cells[i].x, cells[i].y, 0f);
            block.transform.localRotation = Quaternion.identity;
            block.transform.localScale = Vector3.one * 0.9f;

            SpriteRenderer spriteRenderer = block.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = blockColor;
                spriteRenderer.sortingOrder = 5;
            }

            blocks[i] = block.transform;
        }
    }

    public void MoveLeft()
    {
        if (CanControl())
        {
            TryMove(Vector3.left);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMove();
            }
        }
    }

    public void MoveRight()
    {
        if (CanControl())
        {
            TryMove(Vector3.right);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMove();
            }
        }
    }

    public void SoftDrop()
    {
        SoftDrop(true);
    }

    private void SoftDrop(bool addScore)
    {
        if (!CanControl())
        {
            return;
        }

        Vector3 targetPosition = transform.position + Vector3.down;

        if (TetrisBoard.Instance.IsValidPosition(this, targetPosition, cells))
        {
            transform.position = targetPosition;
            if (AudioManager.Instance != null && addScore)
            {
                AudioManager.Instance.PlaySoftDrop();
            }

            if (addScore && GameManager.Instance != null)
            {
                GameManager.Instance.AddSoftDropScore();
            }
        }
        else
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayHardDrop();
            }
            StopTetromino();
        }
    }

    public void HardDrop()
    {
        if (!CanControl())
        {
            return;
        }

        int droppedCells = 0;

        while (true)
        {
            Vector3 targetPosition = transform.position + Vector3.down;

            if (TetrisBoard.Instance.IsValidPosition(this, targetPosition, cells))
            {
                transform.position = targetPosition;
                droppedCells++;
            }
            else
            {
                break;
            }
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddHardDropScore(droppedCells);
        }

        StopTetromino();
    }

    public void Rotate()
    {
        if (!CanControl())
        {
            return;
        }

        if (type == TetrominoType.O)
        {
            return;
        }

        Vector2Int[] rotatedCells = new Vector2Int[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            int oldX = cells[i].x;
            int oldY = cells[i].y;

            rotatedCells[i] = new Vector2Int(oldY, -oldX);
        }

        if (TetrisBoard.Instance.IsValidPosition(this, transform.position, rotatedCells))
        {
            cells = rotatedCells;
            UpdateBlockPositions();
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayRotate();
            }
        }
    }

    private void TryMove(Vector3 direction)
    {
        Vector3 targetPosition = transform.position + direction;

        if (TetrisBoard.Instance.IsValidPosition(this, targetPosition, cells))
        {
            transform.position = targetPosition;
        }
    }

    private bool CanControl()
    {
        if (isStopped)
        {
            return false;
        }

        if (GameManager.Instance == null)
        {
            return true;
        }

        return !GameManager.Instance.isGameOver && !GameManager.Instance.isPaused;
    }

    private void UpdateBlockPositions()
    {
        for (int i = 0; i < blocks.Length; i++)
        {
            blocks[i].localPosition = new Vector3(cells[i].x, cells[i].y, 0f);
        }
    }

    private void StopTetromino()
    {
        if (isStopped)
        {
            return;
        }

        isStopped = true;

        TetrisBoard.Instance.LockTetromino(this);

        TetrominoSpawner spawner = FindFirstObjectByType<TetrominoSpawner>();

        if (spawner != null)
        {
            spawner.SpawnRandomTetromino();
        }
        else
        {
            Debug.LogError("Không tìm thấy TetrominoSpawner trong Scene.");
        }
    }

    public Transform[] GetBlocks()
    {
        return blocks;
    }
}