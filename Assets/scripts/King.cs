using System.Collections.Generic;
using UnityEngine;

public class King : ChessPiece
{
    public override List<Vector2Int> GetLegalMoves()
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        Vector2Int[] dirs =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right,
            new Vector2Int(1,1),
            new Vector2Int(-1,1),
            new Vector2Int(1,-1),
            new Vector2Int(-1,-1)
        };

        foreach (var d in dirs)
        {
            Vector2Int pos = boardPos + d;

            if (!board.IsInsideBoard(pos))
                continue;

            if (board.IsEmpty(pos) || IsEnemy(pos))
                moves.Add(pos);
        }

        return moves;
    }
}
