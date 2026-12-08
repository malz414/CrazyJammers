using Code.Core.Events;
using Code.Utility.Events;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using EasyTransition;

public class FadeOutEvent : IBusEvent
{
    public UICategoryEnums category { get; private set; }

    public FadeOutEvent(UICategoryEnums category)
    {
        this.category = category;
    }
}

public class FadeInEvent : IBusEvent
{
    public UICategoryEnums category { get; private set; }

    public FadeInEvent(UICategoryEnums category)
    {
        this.category = category;
    }
}

public class FadeScreen : MonoBehaviour
{
    private bool skipped;
    private const float FADE_OUT_TIME = 1f;
    private const float FADE_IN_TIME = 1f;
    private const string FIRST_ENDLESS_INTRO_KEY = "FirstEndlessIntroShown";

    [TextArea(3, 10)]
    [SerializeField] string[] introText;
    [TextArea(3, 10)]
    [SerializeField] string[] endlessIntroText;
    [TextArea(3, 10)]
    [SerializeField] string[] enemyQuote;
    [SerializeField] UICategoryEnums category;
    [SerializeField] CanvasGroup fadeScreen;
    [SerializeField] CanvasGroup mainMenuScreen;
    [SerializeField] TextMeshProUGUI prologueTextUI;
    [SerializeField] GameObject skipButton;
    [SerializeField] QuoteBoxManager quoteBoxManager;
    [SerializeField] MainMenuManager mainMenuManager;
    [SerializeField] int quoteNum;
    [SerializeField] float typeSpeed = 0.01f;
    public bool startInstantly;
    public bool FirstMatch;
    public bool firstEndlessRun;
    public bool mainMenu = false;
    public TransitionSettings sequenceTransition;

    void Awake()
    {
        EventBus.Subscribe<FadeOutEvent>(OnFadeOut);
        EventBus.Subscribe<FadeInEvent>(OnFadeIn);
        if (skipButton != null)
        {
            skipButton.SetActive(false);
        }
    }

    void Start()
    {
        if (FirstMatch && !mainMenu)
        {
            StartCoroutine(RunFirstMatchIntroSequence(GetFirstMatchIntroText()));
            return;
        }

        if (firstEndlessRun && !mainMenu)
        {
            bool hasSeenEndlessIntro = PlayerPrefs.GetInt(FIRST_ENDLESS_INTRO_KEY, 0) == 1;
            if (!hasSeenEndlessIntro)
            {
                PlayerPrefs.SetInt(FIRST_ENDLESS_INTRO_KEY, 1);
                PlayerPrefs.Save();
                StartCoroutine(RunFirstMatchIntroSequence(GetEndlessIntroText()));
                return;
            }
        }

        if (startInstantly && !mainMenu)
        {
            if (skipped) return;
            skipped = true;

            if (fadeScreen != null)
            {
                fadeScreen.interactable = false;
                fadeScreen.blocksRaycasts = false;
                LeanTween.alphaCanvas(fadeScreen, 0, 0);
            }

            if (MusicManager.Instance != null)
                MusicManager.Instance.PlayMusic(MusicManager.Instance.prologueMusic2);

            if (quoteBoxManager != null && enemyQuote != null && quoteNum >= 0 && quoteNum < enemyQuote.Length)
                quoteBoxManager.SetQuoteBox(enemyQuote[quoteNum]);
        }
    }

    private string GetFirstMatchIntroText()
    {
        return (introText != null && introText.Length > 0) ? introText[0] : "";
    }

    private string GetEndlessIntroText()
    {
        if (endlessIntroText != null && endlessIntroText.Length > 0 && !string.IsNullOrEmpty(endlessIntroText[0]))
            return endlessIntroText[0];

        return GetFirstMatchIntroText();
    }

    private IEnumerator RunFirstMatchIntroSequence(string textToType)
    {
        skipped = false;

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic(MusicManager.Instance.prologueMusic2);

        if (fadeScreen != null)
        {
            fadeScreen.gameObject.SetActive(true);
            fadeScreen.alpha = 1f;
            fadeScreen.interactable = true;
            fadeScreen.blocksRaycasts = true;
        }

        if (skipButton != null) skipButton.SetActive(true);

        if (prologueTextUI != null && !string.IsNullOrEmpty(textToType))
        {
            yield return StartCoroutine(TypeText(textToType));
        }
    }

    public void SkipToGame()
    {
        if (skipped) return;

        skipped = true;
        StopAllCoroutines();

        if (skipButton != null) skipButton.SetActive(false);

        if (mainMenu && mainMenuManager != null)
        {
            mainMenuManager.HideCredits();
            return;
        }

        if (fadeScreen != null)
        {
            fadeScreen.interactable = false;
            fadeScreen.blocksRaycasts = false;
            LeanTween.alphaCanvas(fadeScreen, 0, FADE_OUT_TIME);
        }

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayMusic(MusicManager.Instance.prologueMusic2);
        }

        if (!mainMenu && quoteBoxManager != null && enemyQuote != null && quoteNum >= 0 && quoteNum < enemyQuote.Length)
        {
            quoteBoxManager.SetQuoteBox(enemyQuote[quoteNum]);
        }
    }

    public void ShowIntro()
    {
        StartCoroutine(RunIntroSequence());
    }

    private IEnumerator TypeText(string textToType)
    {
        prologueTextUI.text = "";
        foreach (char letter in textToType.ToCharArray())
        {
            prologueTextUI.text += letter;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    private void OnFadeOut(FadeOutEvent fadeEvent)
    {
        if (fadeEvent.category != this.category) { return; }
        else if (fadeEvent.category == UICategoryEnums.TransitionUI)
        {
            StartCoroutine(NextBattleTransitionCoroutine());
        }
    }

    private IEnumerator RunIntroSequence()
    {
        skipped = false;

        if (TransitionManager.Instance() != null && sequenceTransition != null)
            TransitionManager.Instance().Transition(sequenceTransition, 0f);

        if (skipButton != null) skipButton.SetActive(true);

        yield return new WaitForSeconds(1f);

        if (mainMenuScreen != null)
        {
            mainMenuScreen.interactable = false;
            mainMenuScreen.blocksRaycasts = false;
            mainMenuScreen.alpha = 0;
        }

        if (prologueTextUI != null && introText != null && introText.Length > 0)
        {
            yield return StartCoroutine(TypeText(introText[0]));
        }

        yield return new WaitForSeconds(5f);

        if (mainMenuManager != null)
        {
            mainMenuManager.HideCredits();
        }
    }

    private IEnumerator NextBattleTransitionCoroutine()
    {
        if (skipButton != null) skipButton.SetActive(true);
        if (prologueTextUI != null && introText != null && introText.Length > 0)
            prologueTextUI.text = introText[0];

        yield return new WaitForSeconds(30f);
        if (fadeScreen != null) LeanTween.alphaCanvas(fadeScreen, 0, FADE_OUT_TIME);
        SkipToGame();
    }

    private void OnFadeIn(FadeInEvent fadeEvent)
    {
        if (fadeEvent.category != this.category) { return; }
        if (fadeScreen != null) LeanTween.alphaCanvas(fadeScreen, 1, FADE_IN_TIME);
    }

    void OnDestroy()
    {
        EventBus.Unsubscribe<FadeOutEvent>(OnFadeOut);
        EventBus.Unsubscribe<FadeInEvent>(OnFadeIn);
    }
}