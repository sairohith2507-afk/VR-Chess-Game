using System.Collections.Generic;
using UnityEngine;

public class Knight : ChessPiece
{
    public override List<Vector2Int> GetLegalMoves()
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        Vector2Int[] jumps =
        {
            new Vector2Int(1,2), new Vector2Int(2,1),
            new Vector2Int(-1,2), new Vector2Int(-2,1),
            new Vector2Int(1,-2), new Vector2Int(2,-1),
            new Vector2Int(-1,-2), new Vector2Int(-2,-1)
        };

        foreach (var j in jumps)
        {
            Vector2Int pos = boardPos + j;
            if (!board.IsInsideBoard(pos)) continue;

            if (board.IsEmpty(pos) || IsEnemy(pos))
                moves.Add(pos);
        }
        return moves;
    }
}
