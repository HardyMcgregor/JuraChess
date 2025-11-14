using System.Collections.Generic;
using UnityEngine;

public class Rook : Piece
{
    public bool hasMoved = false;
    private void Start()
    {
        hasMoved = false;
    }
    public override List<Vector2Int> GetAvailableMoves(Piece[,] board)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        Vector2Int[] directions = {
            new Vector2Int(1, 0),   // Right
            new Vector2Int(-1, 0),  // Left
            new Vector2Int(0, 1),   // Up
            new Vector2Int(0, -1)   // Down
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
