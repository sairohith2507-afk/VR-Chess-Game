using UnityEngine;

public class ChessBoard : MonoBehaviour
{
    public ChessPiece[,] grid = new ChessPiece[8, 8];

    public bool IsInsideBoard(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < 8 && pos.y >= 0 && pos.y < 8;
    }

    public bool IsEmpty(Vector2Int pos)
    {
        return IsInsideBoard(pos) && grid[pos.x, pos.y] == null;
    }

    public ChessPiece GetPiece(Vector2Int pos)
    {
        if (!IsInsideBoard(pos)) return null;
        return grid[pos.x, pos.y];
    }

    public void SetPiece(Vector2Int pos, ChessPiece piece)
    {
        if (!IsInsideBoard(pos)) return;
        grid[pos.x, pos.y] = piece;
    }

    public void ClearSquare(Vector2Int pos)
    {
        if (!IsInsideBoard(pos)) return;
        grid[pos.x, pos.y] = null;
    }
}
