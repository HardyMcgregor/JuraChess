using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Piece : MonoBehaviour, IPointerClickHandler
{
    public int currentX;
    public int currentY;
    public Vector2Int boardPosition;
    public bool isWhite;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.SelectPiece(this);
    }

    public void SetCoordinates(int x, int y)
    {
        currentX = x;
        currentY = y;
        boardPosition = new Vector2Int(x, y);
    }

    public virtual List<Vector2Int> GetAvailableMoves(Piece[,] board)
    {
        return new List<Vector2Int>();
    }
}