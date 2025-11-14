using System.Collections.Generic;
using UnityEngine;

public class Queen : Piece
{
    public override List<Vector2Int> GetAvailableMoves(Piece[,] board)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        // Queen moves like both Rook and Bishop combined
        Vector2Int[] directions = {
            //move like rook
            new Vector2Int(1, 0),   // Right
            new Vector2Int(-1, 0),  // Left
            new Vector2Int(0, 1),   // Up
            new Vector2Int(0, -1),  // Down
            //move like bishop
            new Vector2Int(1, 1),   // Up-Right
            new Vector2Int(1, -1),  // Down-Right
            new Vector2Int(-1, 1),  // Up-Left
            new Vector2Int(-1, -1)  // Down-Left
        };

        foreach (Vector2Int dir in directions)
        {
            int x = currentX;
            int y = currentY;

            while (true)
            {
                x += dir.x;
                y += dir.y;

                if (x < 0 || x >= 8 || y < 0 || y >= 8)
                    break;

                Piece targetPiece = board[x, y];

                if (targetPiece == null)
                {
                    moves.Add(new Vector2Int(x, y));
                }
                else
                {
                    if (targetPiece.isWhite != this.isWhite)
                    {
                        moves.Add(new Vector2Int(x, y)); // can capture
                    }
                    break;
                }
            }
        }

        return moves;
    }
}