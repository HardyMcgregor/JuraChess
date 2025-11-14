using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PromotionPieceUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public string pieceType; 
    private Image image;
    private Color originalColor;
    private Color hoverColor = new Color(1f, 1f, 0.8f, 1f); 

    void Start()
    {
        image = GetComponent<Image>();
        originalColor = image.color;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
        PromotionUI promotionUI = GetComponentInParent<PromotionUI>();
        if (promotionUI != null)
        {
            promotionUI.PromotePawn(pieceType);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (image != null)
        {
            image.color = hoverColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (image != null)
        {
            image.color = originalColor;
        }
    }
}