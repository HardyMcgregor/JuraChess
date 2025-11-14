using System.Collections.Generic;
using UnityEngine;

public class Knight : Piece
{
    public override List<Vector2Int> GetAvailableMoves(Piece[,] board)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        // All possible L-shaped moves
        Vector2Int[] knightMoves = {
            new Vector2Int(2, 1),   // Right 2, Up 1
            new Vector2Int(2, -1),  // Right 2, Down 1
            new Vector2Int(-2, 1),  // Left 2, Up 1
            new Vector2Int(-2, -1), // Left 2, Down 1
            new Vector2Int(1, 2),   // Right 1, Up 2
            new Vector2Int(1, -2),  // Right 1, Down 2
            new Vector2Int(-1, 2),  // Left 1, Up 2
            new Vector2Int(-1, -2)  // Left 1, Down 2
        };

        foreach (Vector2Int move in knightMoves)
        {
            int x = currentX + move.x;
            int y = currentY + move.y;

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
}