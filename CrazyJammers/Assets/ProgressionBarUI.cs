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

    [Header("Fallback Thresholds")]
    public List<int> rankXpThresholds = new List<int> { 2000, 5000, 7500, 10000, 12000 };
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
        int maxRank = (EndlessRankData.Ranks != null && EndlessRankData.Ranks.Length > 0)
            ? EndlessRankData.Ranks.Length - 1
            : 16;

        int previousRank = EndlessModeManager.Instance != null
            ? EndlessModeManager.Instance.LastRunPreviousRank
            : EndlessRankData.CurrentRank;

        int newRank = EndlessModeManager.Instance != null
            ? EndlessModeManager.Instance.LastRunNewRank
            : EndlessRankData.CurrentRank;

        int displayedRank = Mathf.Clamp(previousRank, 0, maxRank);
        int targetRank = Mathf.Clamp(newRank, displayedRank, maxRank);

        int nextRank = Mathf.Min(displayedRank + 1, maxRank);
        int requiredScore = GetThresholdForRank(nextRank);

        if (currentLabelText != null)
        {
            currentLabelText.gameObject.SetActive(true);
            currentLabelText.text = $"Rank {displayedRank}";
        }
        if (upLabelText != null) upLabelText.gameObject.SetActive(false);

        UpdateBarVisuals(0, requiredScore);

        yield return new WaitForSecondsRealtime(startDelay);

        while (displayedRank < targetRank)
        {
            nextRank = Mathf.Min(displayedRank + 1, maxRank);
            requiredScore = GetThresholdForRank(nextRank);

            float elapsed = 0f;
            while (elapsed < fillDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fillDuration);
                int animatedScore = Mathf.RoundToInt(Mathf.Lerp(0, requiredScore, t));
                UpdateBarVisuals(animatedScore, requiredScore);
                yield return null;
            }

            UpdateBarVisuals(requiredScore, requiredScore);

            if (currentLabelText != null) currentLabelText.gameObject.SetActive(false);
            if (upLabelText != null) upLabelText.gameObject.SetActive(true);

            displayedRank = nextRank;

            yield return new WaitForSecondsRealtime(0.75f);

            if (upLabelText != null) upLabelText.gameObject.SetActive(false);
            if (currentLabelText != null)
            {
                currentLabelText.gameObject.SetActive(true);
                currentLabelText.text = $"Rank {displayedRank}";
            }
        }

        if (displayedRank >= maxRank)
        {
            int maxThreshold = GetThresholdForRank(maxRank);
            float elapsed = 0f;
            while (elapsed < fillDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fillDuration);
                int animatedScore = Mathf.RoundToInt(Mathf.Lerp(0, scoreEarned, t));
                UpdateBarVisuals(animatedScore, maxThreshold);
                yield return null;
            }
            UpdateBarVisuals(scoreEarned, maxThreshold);
            yield break;
        }

        int finalNextRank = Mathf.Min(displayedRank + 1, maxRank);
        int finalRequired = GetThresholdForRank(finalNextRank);
        int clampedFinalScore = Mathf.Min(scoreEarned, finalRequired);

        UpdateBarVisuals(0, finalRequired);

        float finalElapsed = 0f;
        while (finalElapsed < fillDuration)
        {
            finalElapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(finalElapsed / fillDuration);
            int animatedScore = Mathf.RoundToInt(Mathf.Lerp(0, clampedFinalScore, t));
            UpdateBarVisuals(animatedScore, finalRequired);
            yield return null;
        }

        UpdateBarVisuals(clampedFinalScore, finalRequired);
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
        if (EndlessRankData.Ranks != null && EndlessRankData.Ranks.Length > 0)
        {
            return Mathf.Max(1, EndlessRankData.GetScoreRequiredForRank(rank));
        }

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