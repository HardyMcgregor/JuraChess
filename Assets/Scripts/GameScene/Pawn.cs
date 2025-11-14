using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class Pawn : Piece
{
    public override List<Vector2Int> GetAvailableMoves(Piece[,] board)
    {
        List<Vector2Int> moves = new List<Vector2Int>();
        int direction = isWhite ? 1 : -1;
        int startRow = isWhite ? 1 : 6;

        // ?i th?ng 1 ô
        if (IsInBounds(currentX, currentY + direction) && board[currentX, currentY + direction] == null)
        {
            moves.Add(new Vector2Int(currentX, currentY + direction));

            // N?u ?ang ? hàng b?t ??u thì ?i 2 ô
            if (currentY == startRow && board[currentX, currentY + direction * 2] == null)
            {
                moves.Add(new Vector2Int(currentX, currentY + direction * 2));
            }
        }

        // ?n chéo trái
        if (IsInBounds(currentX - 1, currentY + direction))
        {
            Piece target = board[currentX - 1, currentY + direction];
            if (target != null && target.isWhite != this.isWhite)
                moves.Add(new Vector2Int(currentX - 1, currentY + direction));
        }

        // ?n chéo ph?i
        if (IsInBounds(currentX + 1, currentY + direction))
        {
            Piece target = board[currentX + 1, currentY + direction];
            if (target != null && target.isWhite != this.isWhite)
                moves.Add(new Vector2Int(currentX + 1, currentY + direction));
        }

        return moves;
    }

    private bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
