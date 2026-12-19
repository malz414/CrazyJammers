using System;
using UnityEngine;

public enum RitualId
{
    Endurance = 0,
    Coverage = 1,
    AilmentPrevention = 2,
    Blessings = 3,
    Summons = 4
}

[Serializable]
public struct RitualOffering
{
    public string itemName;
    public int amount;

    public RitualOffering(string name, int count)
    {
        itemName = name;
        amount = count;
    }
}

public static class RitualData
{
    public const int MAX_LEVEL = 4;

    private const string LEVEL_PREFIX = "RitualLevel_";
    private const string COMPLETED_MATCH_KEY = "RitualHighestCompletedMatch";
    private const string PENDING_RITUAL_MATCH_KEY = "PendingRitualMatch";
    private const string CHAPTER2_UNLOCKED_KEY = "Chapter2Unlocked";

    public static int HighestCompletedMatch
    {
        get => PlayerPrefs.GetInt(COMPLETED_MATCH_KEY, 0);
        set { PlayerPrefs.SetInt(COMPLETED_MATCH_KEY, value); PlayerPrefs.Save(); }
    }

    // 1..4 when the player beat a match and hasn't left RitualScene yet; 0 otherwise
    public static int PendingRitualMatch
    {
        get => PlayerPrefs.GetInt(PENDING_RITUAL_MATCH_KEY, 0);
        set { PlayerPrefs.SetInt(PENDING_RITUAL_MATCH_KEY, value); PlayerPrefs.Save(); }
    }

    public static bool IsSummonsUnlocked =>
        PlayerPrefs.GetInt(CHAPTER2_UNLOCKED_KEY, 0) == 1 || HighestCompletedMatch >= 2;

    public static int GetLevel(RitualId id)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(LEVEL_PREFIX + (int)id, 0), 0, MAX_LEVEL);
    }

    public static void SetLevel(RitualId id, int level)
    {
        PlayerPrefs.SetInt(LEVEL_PREFIX + (int)id, Mathf.Clamp(level, 0, MAX_LEVEL));
        PlayerPrefs.Save();
    }

    // Max level currently allowed based on matches completed (Match 1 -> Lv 1, Match 2 -> Lv 2, etc.)
    public static int GetAllowedLevelCap()
    {
        int matchCap = Mathf.Max(HighestCompletedMatch, PendingRitualMatch);
        return Mathf.Clamp(matchCap, 0, MAX_LEVEL);
    }

    public static bool CanUpgrade(RitualId id)
    {
        if (id == RitualId.Summons && !IsSummonsUnlocked) return false;
        int current = GetLevel(id);
        return current < MAX_LEVEL && current < GetAllowedLevelCap();
    }

    public static bool TryUpgrade(RitualId id)
    {
        if (!CanUpgrade(id)) return false;
        SetLevel(id, GetLevel(id) + 1);
        return true;
    }

    // Call when winning a Standard Mode match (1..5)
    public static void OnMatchWon(int matchNumber)
    {
        if (matchNumber > HighestCompletedMatch)
        {
            HighestCompletedMatch = matchNumber;
        }

        if (matchNumber >= 5)
        {
            MaxAllRituals();
            PendingRitualMatch = 0;
        }
        else
        {
            PendingRitualMatch = matchNumber;
            PlayerPrefs.SetString("SavedLevel", "RitualScene");
            PlayerPrefs.Save();
        }
    }

    // Auto-performs any remaining rituals for the current match when clicking "Next Match"
    public static void AutoCompletePendingRituals()
    {
        int targetLevel = GetAllowedLevelCap();

        foreach (RitualId id in Enum.GetValues(typeof(RitualId)))
        {
            if (id == RitualId.Summons && !IsSummonsUnlocked) continue;
            if (GetLevel(id) < targetLevel)
            {
                SetLevel(id, targetLevel);
            }
        }

        PendingRitualMatch = 0;
    }

    public static void MaxAllRituals()
    {
        PlayerPrefs.SetInt(CHAPTER2_UNLOCKED_KEY, 1);
        foreach (RitualId id in Enum.GetValues(typeof(RitualId)))
        {
            SetLevel(id, MAX_LEVEL);
        }
    }

    public static void ResetAllRituals()
    {
        foreach (RitualId id in Enum.GetValues(typeof(RitualId)))
        {
            PlayerPrefs.DeleteKey(LEVEL_PREFIX + (int)id);
        }
        PlayerPrefs.DeleteKey(COMPLETED_MATCH_KEY);
        PlayerPrefs.DeleteKey(PENDING_RITUAL_MATCH_KEY);
        PlayerPrefs.DeleteKey(CHAPTER2_UNLOCKED_KEY);
        PlayerPrefs.Save();
    }

    public static string GetNextMatchSceneName()
    {
        int nextMatch = Mathf.Clamp(Mathf.Max(HighestCompletedMatch, PendingRitualMatch) + 1, 1, 5);
        return $"GameScene(LVL{nextMatch})";
    }

    // --- BULLET POINT DESCRIPTIONS (Up to 3 slots per ritual) ---
    public static int GetBulletCount(RitualId id)
    {
        switch (id)
        {
            case RitualId.Endurance: return 1;
            case RitualId.Coverage: return 2;
            case RitualId.AilmentPrevention: return 3;
            case RitualId.Blessings: return 2;
            case RitualId.Summons: return 3;
            default: return 1;
        }
    }

    public static void GetBulletState(RitualId id, int level, int bulletIndex, out bool isUnlocked, out string text)
    {
        isUnlocked = false;
        text = "-?????";

        switch (id)
        {
            case RitualId.Endurance:
                if (bulletIndex == 0)
                {
                    isUnlocked = level >= 1;
                    string pct = level <= 1 ? "5%" : level == 2 ? "7.5%" : level == 3 ? "10%" : "15%";
                    text = $"-{pct} chance to survive a KO attack or status effect with 1 HP (cannot activate consecutively).";
                }
                break;

            case RitualId.Coverage:
                if (bulletIndex == 0)
                {
                    isUnlocked = level >= 1;
                    string pct = level <= 1 ? "10%" : level == 2 ? "15%" : level == 3 ? "20%" : "25%";
                    text = $"-{pct} damage reduction shield when using an item (does not work with Blessed Amulet).";
                }
                else if (bulletIndex == 1)
                {
                    isUnlocked = level >= 4;
                    text = isUnlocked ? "-Also lets you evade 1 random enemy move." : "-?????";
                }
                break;

            case RitualId.AilmentPrevention:
                string ailmentPct = level >= 4 ? "10%" : "5%";
                if (bulletIndex == 0)
                {
                    isUnlocked = level >= 1;
                    text = $"-{ailmentPct} chance of preventing Paralysis.";
                }
                else if (bulletIndex == 1)
                {
                    isUnlocked = level >= 2;
                    text = isUnlocked ? $"-{ailmentPct} chance of preventing Burn." : "-?????";
                }
                else if (bulletIndex == 2)
                {
                    isUnlocked = level >= 3;
                    text = isUnlocked ? $"-{ailmentPct} chance of preventing Doom." : "-?????";
                }
                break;

            case RitualId.Blessings:
                if (bulletIndex == 0)
                {
                    isUnlocked = level >= 1;
                    if (level <= 1)
                        text = "-5% chance to heal HP or cure status (15% below 10% HP; 20% if afflicted 3+ turns). Once per 3 turns.";
                    else if (level == 2)
                        text = "-10% chance to heal HP or cure status (20% below 10% HP; 25% if afflicted 3+ turns). Once per 3 turns.";
                    else if (level == 3)
                        text = "-15% chance to heal HP or cure status (20% below 10% HP; 25% if afflicted 3+ turns). Once per 3 turns.";
                    else
                        text = "-20% chance to heal HP or cure status (25% below 10% HP; 30% if afflicted 3+ turns). Once per 3 turns.";
                }
                else if (bulletIndex == 1)
                {
                    isUnlocked = level >= 4;
                    text = isUnlocked ? "-Additional 5% chance of protecting you from 1 random move." : "-?????";
                }
                break;

            case RitualId.Summons:
                string weatherPct = level >= 4 ? "15%" : "10%";
                if (bulletIndex == 0)
                {
                    isUnlocked = level >= 1;
                    text = $"-{weatherPct} chance of activating Fog.";
                }
                else if (bulletIndex == 1)
                {
                    isUnlocked = level >= 2;
                    text = isUnlocked ? $"-{weatherPct} chance of activating Fire." : "-?????";
                }
                else if (bulletIndex == 2)
                {
                    isUnlocked = level >= 3;
                    text = isUnlocked ? $"-{weatherPct} chance of activating Thunder." : "-?????";
                }
                break;
        }
    }

    // --- OFFERING REQUIREMENTS (Endurance from doc; placeholders for others until finalized) ---
    public static RitualOffering[] GetOfferingsForLevel(RitualId id, int targetLevel)
    {
        if (targetLevel < 1 || targetLevel > MAX_LEVEL) return Array.Empty<RitualOffering>();

        if (id == RitualId.Endurance)
        {
            switch (targetLevel)
            {
                case 1: return new[] { new RitualOffering("Knight Skull", 1) };
                case 2: return new[] { new RitualOffering("Knight Skull", 1), new RitualOffering("Swordsman Vein", 2) };
                case 3: return new[] { new RitualOffering("Mage's Brain", 1), new RitualOffering("Cleric's Heart", 1) };
                case 4: return new[] { new RitualOffering("Archer Eyeball", 2) };
            }
        }

        // Placeholders for Coverage, Ailment Prevention, Blessings, Summons
        switch (targetLevel)
        {
            case 1: return new[] { new RitualOffering("Placeholder Offering A", 1) };
            case 2: return new[] { new RitualOffering("Placeholder Offering A", 1), new RitualOffering("Placeholder Offering B", 2) };
            case 3: return new[] { new RitualOffering("Placeholder Offering B", 1), new RitualOffering("Placeholder Offering C", 1) };
            case 4: return new[] { new RitualOffering("Placeholder Offering C", 2), new RitualOffering("Placeholder Offering D", 1) };
            default: return Array.Empty<RitualOffering>();
        }
    }

    // --- COMBAT HELPERS (Ready to plug into Hero/TurnManager) ---
    public static float GetEnduranceSurviveChance(bool isEndlessMode)
    {
        int lv = isEndlessMode ? MAX_LEVEL : GetLevel(RitualId.Endurance);
        switch (lv)
        {
            case 1: return 0.05f;
            case 2: return 0.075f;
            case 3: return 0.10f;
            case 4: return 0.15f;
            default: return 0f;
        }
    }

    public static float GetCoverageItemShield(bool isEndlessMode)
    {
        int lv = isEndlessMode ? MAX_LEVEL : GetLevel(RitualId.Coverage);
        switch (lv)
        {
            case 1: return 0.10f;
            case 2: return 0.15f;
            case 3: return 0.20f;
            case 4: return 0.25f;
            default: return 0f;
        }
    }
    public static bool HasCoverageEvade(bool isEndlessMode)
    {
        int lv = isEndlessMode ? MAX_LEVEL : GetLevel(RitualId.Coverage);
        return lv >= 4;
    }

    public static float GetAilmentPreventionChance(string ailmentType, bool isEndlessMode)
    {
        int lv = isEndlessMode ? MAX_LEVEL : GetLevel(RitualId.AilmentPrevention);
        if (lv <= 0) return 0f;

        float pct = lv >= 4 ? 0.10f : 0.05f;

        switch (ailmentType)
        {
            case "Paralysis": return lv >= 1 ? pct : 0f;
            case "Burn":      return lv >= 2 ? pct : 0f;
            case "Doom":      return lv >= 3 ? pct : 0f;
            default:          return 0f;
        }
    }

    public static float GetBlessingTriggerChance(bool isEndlessMode, bool isLowHp, bool isAfflictedThreePlusTurns)
    {
        int lv = isEndlessMode ? MAX_LEVEL : GetLevel(RitualId.Blessings);
        if (lv <= 0) return 0f;

        if (isAfflictedThreePlusTurns)
        {
            switch (lv)
            {
                case 1: return 0.20f;
                case 2: return 0.25f;
                case 3: return 0.25f;
                default: return 0.30f;
            }
        }

        if (isLowHp)
        {
            switch (lv)
            {
                case 1: return 0.15f;
                case 2: return 0.20f;
                case 3: return 0.20f;
                default: return 0.25f;
            }
        }

        switch (lv)
        {
            case 1: return 0.05f;
            case 2: return 0.10f;
            case 3: return 0.15f;
            default: return 0.20f;
        }
    }

    public static bool HasBlessingMoveProtection(bool isEndlessMode)
    {
        int lv = isEndlessMode ? MAX_LEVEL : GetLevel(RitualId.Blessings);
        return lv >= 4;
    }
}