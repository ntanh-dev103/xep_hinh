using System.Collections;
using UnityEngine;

public class TetrisBoard : MonoBehaviour
{
    public static TetrisBoard Instance { get; private set; }

    [Header("Board Size")]
    public int width = 10;
    public int height = 20;

    [Header("Clear Line Effect")]
    public float clearFlashDuration = 0.08f;
    public int clearFlashCount = 3;
    public Color clearFlashColor = Color.white;

    private Transform[,] grid;
    private bool isClearing;

    private void Awake()
    {
        Instance = this;
        grid = new Transform[width, height];
    }

    public bool IsValidPosition(Tetromino tetromino, Vector3 targetWorldPosition, Vector2Int[] targetCells)
    {
        foreach (Vector2Int cell in targetCells)
        {
            Vector3 worldCellPosition = targetWorldPosition + new Vector3(cell.x, cell.y, 0f);
            Vector2Int boardPosition = WorldToBoardPosition(worldCellPosition);

            if (boardPosition.x < 0 || boardPosition.x >= width)
                return false;

            if (boardPosition.y < 0 || boardPosition.y >= height)
                return false;

            if (grid[boardPosition.x, boardPosition.y] != null)
                return false;
        }

        return true;
    }

    public Vector3 GetSpawnWorldPosition()
    {
        int spawnX = width / 2;
        int spawnY = height - 3;
        return BoardToWorldPosition(new Vector2Int(spawnX, spawnY));
    }

    public void LockTetromino(Tetromino tetromino)
    {
        Transform[] blocks = tetromino.GetBlocks();

        for (int i = 0; i < tetromino.cells.Length; i++)
        {
            Vector3 worldCellPosition = tetromino.transform.position + new Vector3(tetromino.cells[i].x, tetromino.cells[i].y, 0f);
            Vector2Int boardPosition = WorldToBoardPosition(worldCellPosition);

            if (boardPosition.x < 0 || boardPosition.x >= width ||
                boardPosition.y < 0 || boardPosition.y >= height)
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.GameOver();

                return;
            }

            Transform block = blocks[i];
            block.SetParent(transform);
            block.position = BoardToWorldPosition(boardPosition);

            grid[boardPosition.x, boardPosition.y] = block;
        }

        Destroy(tetromino.gameObject);

        if (!isClearing)
        {
            StartCoroutine(ClearFullLinesWithEffect());
        }
    }

    private IEnumerator ClearFullLinesWithEffect()
    {
        isClearing = true;

        int clearedLines = 0;

        for (int y = 0; y < height; y++)
        {
            if (IsLineFull(y))
            {
                yield return StartCoroutine(FlashLine(y));

                ClearLine(y);
                MoveLinesDown(y + 1);

                clearedLines++;
                y--;
            }
        }

        if (clearedLines > 0)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayClearLine();

            if (GameManager.Instance != null)
                GameManager.Instance.AddScoreByClearedLines(clearedLines);
        }

        isClearing = false;
    }

    private IEnumerator FlashLine(int y)
    {
        Color[] originalColors = new Color[width];

        for (int x = 0; x < width; x++)
        {
            SpriteRenderer sr = grid[x, y].GetComponent<SpriteRenderer>();
            if (sr != null)
                originalColors[x] = sr.color;
        }

        for (int i = 0; i < clearFlashCount; i++)
        {
            SetLineColor(y, clearFlashColor);
            yield return new WaitForSeconds(clearFlashDuration);

            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] == null)
                    continue;

                SpriteRenderer sr = grid[x, y].GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.color = originalColors[x];
            }

            yield return new WaitForSeconds(clearFlashDuration);
        }
    }

    private void SetLineColor(int y, Color color)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null)
                continue;

            SpriteRenderer sr = grid[x, y].GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = color;
        }
    }

    private bool IsLineFull(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null)
                return false;
        }

        return true;
    }

    private void ClearLine(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] != null)
            {
                Destroy(grid[x, y].gameObject);
                grid[x, y] = null;
            }
        }
    }

    private void MoveLinesDown(int startY)
    {
        for (int y = startY; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] != null)
                {
                    grid[x, y - 1] = grid[x, y];
                    grid[x, y] = null;

                    grid[x, y - 1].position = BoardToWorldPosition(new Vector2Int(x, y - 1));
                }
            }
        }
    }

    public Vector2Int WorldToBoardPosition(Vector3 worldPosition)
    {
        Vector3 localPosition = transform.InverseTransformPoint(worldPosition);

        int x = Mathf.RoundToInt(localPosition.x + width / 2f - 0.5f);
        int y = Mathf.RoundToInt(localPosition.y + height / 2f - 0.5f);

        return new Vector2Int(x, y);
    }

    public Vector3 BoardToWorldPosition(Vector2Int boardPosition)
    {
        float localX = -width / 2f + 0.5f + boardPosition.x;
        float localY = -height / 2f + 0.5f + boardPosition.y;

        Vector3 localPosition = new Vector3(localX, localY, 0f);
        return transform.TransformPoint(localPosition);
    }
}