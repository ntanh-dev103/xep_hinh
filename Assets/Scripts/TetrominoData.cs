using UnityEngine;

public enum TetrominoType
{
    I,
    O,
    T,
    S,
    Z,
    J,
    L
}

[System.Serializable]
public class TetrominoShape
{
    public TetrominoType type;
    public Color color;
    public Vector2Int[] cells;
}