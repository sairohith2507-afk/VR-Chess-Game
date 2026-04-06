using System.Collections.Generic;
using UnityEngine;

public class Pawn : ChessPiece
{
    public override List<Vector2Int> GetLegalMoves()
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        int dir = isWhite ? 1 : -1;

        Vector2Int one = boardPos + new Vector2Int(0, dir);
        if (board.IsEmpty(one))
        {
            moves.Add(one);

            Vector2Int two = boardPos + new Vector2Int(0, dir * 2);
            if (!hasMoved && board.IsEmpty(two))
                moves.Add(two);
        }

        Vector2Int left = boardPos + new Vector2Int(-1, dir);
        Vector2Int right = boardPos + new Vector2Int(1, dir);

        if (board.IsInsideBoard(left) && IsEnemy(left))
            moves.Add(left);

        if (board.IsInsideBoard(right) && IsEnemy(right))
            moves.Add(right);

        return moves;
    }
}
