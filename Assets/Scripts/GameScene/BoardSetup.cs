using UnityEngine;
using UnityEngine.UI;

public class BoardSetup : MonoBehaviour
{
    [Header("Board Settings")]
    public RectTransform boardTransform;

    [Header("Tile Colors")]
    public Color lightTileColor = Color.white;
    public Color darkTileColor = new Color(0.2f, 0.2f, 0.2f);

    void Start()
    {
        SetupBoard();
    }

    private void SetupBoard()
    {
        if (boardTransform == null)
        {
            Debug.LogError("Board Transform is not assigned!");
            return;
        }

        SetupTiles();
    }

    private void SetupTiles()
    {
        int rowCount = 8;
        int colCount = 8;

        for (int i = 0; i < boardTransform.childCount; i++)
        {
            Transform tile = boardTransform.GetChild(i);

            int row = i / colCount;
            int col = i % colCount;

            char colLetter = (char)('A' + col);
            int rowNumber = rowCount - row;

            tile.name = $"Tile_{colLetter}{rowNumber}";

            Image img = tile.GetComponent<Image>();
            if (img != null)
            {
                bool isBlack = (row + col) % 2 == 1;
                img.color = isBlack ? darkTileColor : lightTileColor;
            }
        }
    }
}