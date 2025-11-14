using UnityEngine;
using UnityEngine.EventSystems;

public class HighlightTile : MonoBehaviour, IPointerClickHandler
{
    public Vector2Int movePosition;

    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.MoveSelectedPieceTo(movePosition);
    }
}
