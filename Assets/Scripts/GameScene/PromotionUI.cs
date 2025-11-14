using UnityEngine;
using UnityEngine.UI;

public class PromotionUI : MonoBehaviour
{
    [Header("Promotion UI Images - These will show the piece options")]
    public Image queenImage;
    public Image rookImage;
    public Image bishopImage;
    public Image knightImage;

    [Header("White Piece Prefabs")]
    public GameObject whiteQueenPrefab;
    public GameObject whiteRookPrefab;
    public GameObject whiteBishopPrefab;
    public GameObject whiteKnightPrefab;

    [Header("Black Piece Prefabs")]
    public GameObject blackQueenPrefab;
    public GameObject blackRookPrefab;
    public GameObject blackBishopPrefab;
    public GameObject blackKnightPrefab;

    private Pawn promotingPawn;
    private Vector2Int promotionPosition;

    void Start()
    {
        SetupPromotionPiece(queenImage, "Queen");
        SetupPromotionPiece(rookImage, "Rook");
        SetupPromotionPiece(bishopImage, "Bishop");
        SetupPromotionPiece(knightImage, "Knight");
    }

    private void SetupPromotionPiece(Image pieceImage, string pieceType)
    {
        PromotionPieceUI pieceUI = pieceImage.GetComponent<PromotionPieceUI>();
        if (pieceUI == null)
        {
            pieceUI = pieceImage.gameObject.AddComponent<PromotionPieceUI>();
        }
        pieceUI.pieceType = pieceType;
    }

    public void ShowPromotionUI(Pawn pawn, Vector2Int pos)
    {
        promotingPawn = pawn;
        promotionPosition = pos;
        UpdatePromotionImages(pawn.isWhite);
        gameObject.SetActive(true);
    }

    private void UpdatePromotionImages(bool isWhite)
    {
        UpdateImageFromPrefab(queenImage, isWhite ? whiteQueenPrefab : blackQueenPrefab);
        UpdateImageFromPrefab(rookImage, isWhite ? whiteRookPrefab : blackRookPrefab);
        UpdateImageFromPrefab(bishopImage, isWhite ? whiteBishopPrefab : blackBishopPrefab);
        UpdateImageFromPrefab(knightImage, isWhite ? whiteKnightPrefab : blackKnightPrefab);
    }

    private void UpdateImageFromPrefab(Image targetImage, GameObject prefab)
    {
        if (prefab != null)
        {
            Image prefabImage = prefab.GetComponent<Image>();
            if (prefabImage != null)
            {
                targetImage.sprite = prefabImage.sprite;
                targetImage.color = prefabImage.color;
            }
        }
    }

    public void PromotePawn(string pieceType)
    {
        GameManager.Instance.CompletePawnPromotion(promotingPawn, promotionPosition, pieceType);
        gameObject.SetActive(false);
    }
}