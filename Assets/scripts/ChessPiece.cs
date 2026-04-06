using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class ChessPiece : MonoBehaviour
{
    public bool isWhite;
    public Vector2Int boardPos;
    public bool hasMoved;

    protected ChessBoard board;
    protected Rigidbody rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Start state: board-la stable
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    protected virtual void Start()
    {
        board = FindObjectOfType<ChessBoard>();
        board.SetPiece(boardPos, this);
        SnapToBoard();
    }

    public void SnapToBoard()
    {
        if (board == null) return;

        float y = board.transform.position.y;
        transform.position = new Vector3(boardPos.x, y, boardPos.y);
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    public void MoveTo(Vector2Int newPos)
    {
        board.ClearSquare(boardPos);
        boardPos = newPos;
        board.SetPiece(boardPos, this);
        SnapToBoard();
        hasMoved = true;
    }

    // Physics control (VR)
    public void EnablePhysics()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    public void DisablePhysics()
    {
        rb.useGravity = false;
        rb.isKinematic = true;
        SnapToBoard();
    }

    protected bool IsEnemy(Vector2Int pos)
    {
        ChessPiece p = board.GetPiece(pos);
        return p != null && p.isWhite != isWhite;
    }

    public abstract List<Vector2Int> GetLegalMoves();
}
