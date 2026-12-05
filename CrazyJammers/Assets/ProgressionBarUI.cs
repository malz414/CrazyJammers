using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ProgressionBarUI : MonoBehaviour
{
    [Header("UI References")]
    public Image fillImage;
    public TextMeshProUGUI currentLabelText;
    public TextMeshProUGUI upLabelText;
    public TextMeshProUGUI xpNumbersText;

    [Header("Animation Settings")]
    public float startDelay = 0.35f;
    public float fillDuration = 1.25f;

    [Header("Endless Rank Thresholds")]
    public List<int> rankXpThresholds = new List<int> { 5000, 10000, 20000, 35000, 50000 };
    public int overflowThresholdStep = 20000;

    private Coroutine activeRoutine;

    public void PlayEndlessRankAnimation(int scoreEarned)
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(EndlessRankRoutine(scoreEarned));
    }

    public void PlayRegularLevelUpAnimation(int startingLevel, int expAmount = 2000)
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(RegularLevelUpRoutine(startingLevel, expAmount));
    }

    private IEnumerator EndlessRankRoutine(int scoreEarned)
{
    int currentRank = PlayerPrefs.GetInt("EndlessRank", 1);
    int currentXp = PlayerPrefs.GetInt("EndlessRankXP", 0);
    int requiredXp = GetThresholdForRank(currentRank);
    int remainingXpToAdd = scoreEarned;

    if (currentLabelText != null)
    {
        currentLabelText.gameObject.SetActive(true);
        currentLabelText.text = $"Rank {currentRank}";
    }
    if (upLabelText != null) upLabelText.gameObject.SetActive(false);

    UpdateBarVisuals(currentXp, requiredXp);

    yield return new WaitForSecondsRealtime(startDelay);

    while (remainingXpToAdd > 0)
    {
        int startXp = currentXp;
        int xpNeededToCap = requiredXp - currentXp;
        int xpAddedThisStep = Mathf.Min(remainingXpToAdd, xpNeededToCap);
        int endXp = startXp + xpAddedThisStep;

        float elapsed = 0f;
        while (elapsed < fillDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fillDuration);
            int animatedXp = Mathf.RoundToInt(Mathf.Lerp(startXp, endXp, t));
            UpdateBarVisuals(animatedXp, requiredXp);
            yield return null;
        }

        UpdateBarVisuals(endXp, requiredXp);
        currentXp = endXp;
        remainingXpToAdd -= xpAddedThisStep;

        if (currentXp >= requiredXp)
        {
            if (currentLabelText != null) currentLabelText.gameObject.SetActive(false);
            if (upLabelText != null) upLabelText.gameObject.SetActive(true);

            currentRank++;
            currentXp = 0;
            requiredXp = GetThresholdForRank(currentRank);

            yield return new WaitForSecondsRealtime(0.75f);

            if (upLabelText != null) upLabelText.gameObject.SetActive(false);
            if (currentLabelText != null)
            {
                currentLabelText.gameObject.SetActive(true);
                currentLabelText.text = $"Rank {currentRank}";
            }

            UpdateBarVisuals(0, requiredXp);
        }
    }

    PlayerPrefs.SetInt("EndlessRank", currentRank);
    PlayerPrefs.SetInt("EndlessRankXP", currentXp);
    PlayerPrefs.Save();
}

    private IEnumerator RegularLevelUpRoutine(int startingLevel, int expAmount)
    {
        if (currentLabelText != null)
        {
            currentLabelText.gameObject.SetActive(true);
            currentLabelText.text = $"Level {startingLevel}";
        }
        if (upLabelText != null) upLabelText.gameObject.SetActive(false);

        UpdateBarVisuals(0, expAmount);

        yield return new WaitForSecondsRealtime(startDelay);

        float elapsed = 0f;
        while (elapsed < fillDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fillDuration);
            int animatedXp = Mathf.RoundToInt(Mathf.Lerp(0, expAmount, t));
            UpdateBarVisuals(animatedXp, expAmount);
            yield return null;
        }

        UpdateBarVisuals(expAmount, expAmount);

        if (currentLabelText != null) currentLabelText.gameObject.SetActive(false);
        if (upLabelText != null) upLabelText.gameObject.SetActive(true);
    }

    private void UpdateBarVisuals(int current, int required)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = required > 0 ? Mathf.Clamp01((float)current / required) : 1f;
        }
        if (xpNumbersText != null)
        {
            xpNumbersText.text = $"{current}/{required}";
        }
    }

    private int GetThresholdForRank(int rank)
    {
        int index = Mathf.Max(0, rank - 1);
        if (rankXpThresholds != null && index < rankXpThresholds.Count)
        {
            return Mathf.Max(1, rankXpThresholds[index]);
        }

        int lastDefined = (rankXpThresholds != null && rankXpThresholds.Count > 0)
            ? rankXpThresholds[rankXpThresholds.Count - 1]
            : 50000;
        int extraRanks = index - (rankXpThresholds != null ? rankXpThresholds.Count - 1 : 0);
        return lastDefined + (extraRanks * overflowThresholdStep);
    }
}