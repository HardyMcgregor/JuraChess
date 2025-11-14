using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class GameStartManager : MonoBehaviour
{
    public Button pvpButton;
    public Button pveButton;
    public GameObject titleGame;
    public GameObject modeSelection;
    public CanvasGroup buttonGroup;

    public enum AIDifficulty { Kid = 1, Teen = 2, Dad = 3, GrandFather = 4 }
    public static bool isPvEMode = false;
    public static AIDifficulty selectedDifficulty = AIDifficulty.Kid;

    void Start()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameStartSound();
        FadeInTitle();
        FadeInButton();
    }

    private void FadeInTitle()
    {
        Text titleText = titleGame.GetComponent<Text>();
        if (titleText != null)
        {
            Color textColor = titleText.color;
            textColor.a = 0f;
            titleText.color = textColor;
            titleText.DOFade(1f, 2f);
        }
    }
    public void FadeInButton()
    {
        if(buttonGroup != null)
        {
            buttonGroup.alpha = 0f;
            buttonGroup.DOFade(1f, 4f);
        }
    }

    public void PlayWithHuman()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
        isPvEMode = false;
        Sequence buttonSequence = DOTween.Sequence();
        buttonSequence.Append(pvpButton.transform.DOScale(0.8f, 0.1f))
            .Append(pvpButton.transform.DOScale(1f, 0.1f))
            .OnComplete(() =>
            {
                SceneManager.LoadScene("GameScene");
            });
    }

    public void PlayWithBot()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayButtonClickSound();
        Sequence buttonSequence = DOTween.Sequence();
        buttonSequence.Append(pveButton.transform.DOScale(0.8f, 0.1f))
            .Append(pveButton.transform.DOScale(1f, 0.1f))
            .OnComplete(() =>
            {
                modeSelection.SetActive(true);
            });
    }

    public void CloseModeSelection()
    {
        modeSelection.SetActive(false);
    }

    public void SelectKid()
    {
        StartAIGame(AIDifficulty.Kid);
    }

    public void SelectTeen()
    {
        StartAIGame(AIDifficulty.Teen);
    }

    public void SelectDad()
    {
        StartAIGame(AIDifficulty.Dad);
    }

    public void SelectGrandFather()
    {
        StartAIGame(AIDifficulty.GrandFather);
    }

    private void StartAIGame(AIDifficulty difficulty)
    {
        isPvEMode = true;
        selectedDifficulty = difficulty;
        SceneManager.LoadScene("GameScene");
    }
}