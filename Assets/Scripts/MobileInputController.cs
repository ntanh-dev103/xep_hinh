using UnityEngine;

public class MobileInputController : MonoBehaviour
{
    private Tetromino GetCurrentTetromino()
    {
        return FindFirstObjectByType<Tetromino>();
    }

    private TetrominoSpawner GetSpawner()
    {
        return FindFirstObjectByType<TetrominoSpawner>();
    }

    public void OnLeftButton()
    {
        Tetromino current = GetCurrentTetromino();

        if (current != null)
        {
            current.MoveLeft();
        }
    }

    public void OnRightButton()
    {
        Tetromino current = GetCurrentTetromino();

        if (current != null)
        {
            current.MoveRight();
        }
    }

    public void OnRotateButton()
    {
        Tetromino current = GetCurrentTetromino();

        if (current != null)
        {
            current.Rotate();
        }
    }

    public void OnDownButton()
    {
        Tetromino current = GetCurrentTetromino();

        if (current != null)
        {
            current.SoftDrop();
        }
    }

    public void OnHardDropButton()
    {
        Tetromino current = GetCurrentTetromino();

        if (current != null)
        {
            current.HardDrop();
        }
    }

    public void OnHoldButton()
    {
        TetrominoSpawner spawner = GetSpawner();

        if (spawner != null)
        {
            spawner.HoldCurrentTetromino();
        }
    }

    public void OnPauseButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TogglePause();
        }
    }

    public void OnRestartButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }
}