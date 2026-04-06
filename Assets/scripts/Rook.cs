using System.Collections.Generic;
using UnityEngine;

public class Rook : ChessPiece
{
    public override List<Vector2Int> GetLegalMoves()
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        Vector2Int[] dirs =
        {
            Vector2Int.up, Vector2Int.down,
            Vector2Int.left, Vector2Int.right
        };

        foreach (var d in dirs)
        {
            Vector2Int pos = boardPos + d;
            while (board.IsInsideBoard(pos))
            {
                if (board.IsEmpty(pos))
                    moves.Add(pos);
                else
                {
                    if (IsEnemy(pos)) moves.Add(pos);
                    break;
                }
                pos += d;
            }
        }
        return moves;
    }
}
