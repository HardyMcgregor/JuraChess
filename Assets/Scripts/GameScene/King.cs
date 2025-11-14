using System.Collections.Generic;
using UnityEngine;

public class King : Piece
{
    public bool hasMoved = false;
    private void Start()
    {
        hasMoved = false;
    }
    public override List<Vector2Int> GetAvailableMoves(Piece[,] board)
    {
        List<Vector2Int> allMoves = GetAllPossibleMoves(board); // Current logic
        allMoves.AddRange(GetCastlingMoves(board));
        List<Vector2Int> safeMoves = new List<Vector2Int>();


        foreach (Vector2Int move in allMoves)
        {
            if (IsSafeMove(move, board))
            {
                safeMoves.Add(move);
            }
        }

        return safeMoves; // Only safe moves are highlighted
    }
    private List<Vector2Int> GetAllPossibleMoves(Piece[,] board) {
        List<Vector2Int> moves = new List<Vector2Int>();

        // King can move 1 square in any direction
        Vector2Int[] directions = {
            new Vector2Int(1, 0),   // Right
            new Vector2Int(-1, 0),  // Left
            new Vector2Int(0, 1),   // Up
            new Vector2Int(0, -1),  // Down
            new Vector2Int(1, 1),   // Up-Right
            new Vector2Int(1, -1),  // Down-Right
            new Vector2Int(-1, 1),  // Up-Left
            new Vector2Int(-1, -1)  // Down-Left
        };

        foreach (Vector2Int dir in directions)
        {
            int x = currentX + dir.x;
            int y = currentY + dir.y;

            // Check bounds
            if (x >= 0 && x < 8 && y >= 0 && y < 8)
            {
                Piece targetPiece = board[x, y];

                // Can move to empty square or capture enemy piece
                if (targetPiece == null || targetPiece.isWhite != this.isWhite)
                {
                    moves.Add(new Vector2Int(x, y));
                }
            }
        }

        return moves;
    }
    private bool IsSafeMove(Vector2Int movePosition, Piece[,] board)
    {
        // Simulate the move
        Vector2Int originalPos = new Vector2Int(currentX, currentY);
        Piece capturedPiece = board[movePosition.x, movePosition.y];

        // Make temporary move
        board[originalPos.x, originalPos.y] = null;
        board[movePosition.x, movePosition.y] = this;

        // Temporarily update king position for the check test
        int oldX = currentX;
        int oldY = currentY;
        currentX = movePosition.x;
        currentY = movePosition.y;

        // Test if king would be in check at new position
        bool wouldBeInCheck = GameManager.Instance.IsKingInCheck(this.isWhite);

        // Restore original position
        currentX = oldX;
        currentY = oldY;
        board[originalPos.x, originalPos.y] = this;
        board[movePosition.x, movePosition.y] = capturedPiece;

        // Move is safe if king wouldn't be in check
        return !wouldBeInCheck;
    }
    private List<Vector2Int> GetCastlingMoves(Piece[,] board)
    {
        List<Vector2Int> castlingMoves = new List<Vector2Int>();

        if (hasMoved || GameManager.Instance.IsKingInCheck(isWhite))
            return castlingMoves;

        int row = isWhite ? 0 : 7;

        // Kingside castling (right)
        if (CanCastle(board, true))
            castlingMoves.Add(new Vector2Int(6, row)); // King moves to g1/g8

        // Queenside castling (left)  
        if (CanCastle(board, false))
            castlingMoves.Add(new Vector2Int(2, row)); // King moves to c1/c8

        return castlingMoves;
    }

    private bool CanCastle(Piece[,] board, bool kingside)
    {
        int row = isWhite ? 0 : 7;
        int rookCol = kingside ? 7 : 0;

        // Check if rook exists and hasn't moved
        Piece rook = board[rookCol, row];
        if (rook == null || !(rook is Rook) || ((Rook)rook).hasMoved)
            return false;

        // Check path is clear
        int start = kingside ? currentX + 1 : 1;
        int end = kingside ? rookCol : currentX;

        for (int x = start; x < end; x++)
        {
            if (board[x, row] != null)
                return false;
        }

        // Check king doesn't move through check
        int step = kingside ? 1 : -1;
        for (int x = currentX; x != currentX + (step * 3); x += step)
        {
            if (x != currentX) // Don't check starting position
            {
                Vector2Int testPos = new Vector2Int(x, row);
                if (!IsSafeMove(testPos, board))
                    return false;
            }
        }

        return true;
    }

}