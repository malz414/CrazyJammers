using System;
using System.Collections.Generic;
using UnityEngine;

public enum BadgeId
{
    
    Survival = 1,    // Rank 1: 15% chance to survive lethal hit/status with 1 HP (no consecutive proc)
    MaxHp = 2,       // Rank 2: Drop rate boost (future mechanic)
    Bide = 3,       // Rank 3: Bide up to 3x in a row + bide power-up
    Move = 4,       // Rank 4: Base move pool up to 5 (without Bide)
    Cleric = 5,     // Rank 5: Ultimate heals 20% Max HP
    Archer = 6,     // Rank 6: 30% chance to paralyze next wave/set of enemies after Ultimate
    Mage = 7,       // Rank 7: 20% chance to burn next wave/set of enemies after Ultimate
    Knight = 8,     // Rank 8: Next wave/set of enemies after Ultimate starts with -15% HP
    Recovery = 9,   // Rank 9: Full HP & cure status every 10 waves
    Max = 10,       // Rank 10: Increase Boss Max HP
    Haste = 11,     // Rank 11: Player status duration -1 turn
    Extend = 12,    // Rank 12: Enemy status duration +1 turn
    Inflict = 13,   // Rank 13: Enemy can have Burn & Paralysis simultaneously
    Paralysis = 14, // Rank 14: Auto-Bide when Boss is paralyzed
    BideDef = 15,   // Rank 15: Greater Bide defense shield
    Supreme = 16    // Rank 16: Max Bide power + unlocks Global Leaderboard
}

[Serializable]
public struct RankThreshold
{
    public int rank;
    public int requiredRunScore;
    public BadgeId unlockedBadge;
    public string badgeName;
    [TextArea(2, 4)] public string description;
    public bool easyStarterBadge;
}

public static class EndlessRankData
{
    private const string BEST_RUN_SCORE_KEY = "EndlessBestRunScore";
    private const string CURRENT_RANK_KEY = "EndlessCurrentRank";
    private const string LEADERBOARD_UNLOCKED_KEY = "GlobalLeaderboardUnlocked";

    public static readonly RankThreshold[] Ranks = new RankThreshold[]
    {
        new RankThreshold { rank = 0,  requiredRunScore = 0,     unlockedBadge = 0,               badgeName = "Unranked",        description = "Starting rank.", easyStarterBadge = false },
        new RankThreshold { rank = 1,  requiredRunScore = 2000,  unlockedBadge = BadgeId.Survival,  badgeName = "Survival Badge",  description = "15% chance to survive a KO hit or status with 1 HP (cannot trigger consecutively).", easyStarterBadge = true },
        new RankThreshold { rank = 2,  requiredRunScore = 5000,  unlockedBadge = BadgeId.MaxHp,     badgeName = "Max HP Badge",    description = "Increases Boss Max HP by 25%.", easyStarterBadge = true },
        new RankThreshold { rank = 3,  requiredRunScore = 7500,  unlockedBadge = BadgeId.Bide,      badgeName = "Bide Badge",      description = "Bide up to 3 times in a row with extra power.", easyStarterBadge = false },
        new RankThreshold { rank = 4,  requiredRunScore = 10000, unlockedBadge = BadgeId.Cleric,    badgeName = "Cleric Badge",    description = "Ultimate Move restores 20% of Max HP.", easyStarterBadge = true },
        new RankThreshold { rank = 5,  requiredRunScore = 12000, unlockedBadge = BadgeId.Archer,    badgeName = "Archer Badge",    description = "30% chance to paralyze the next set of enemies after Ultimate.", easyStarterBadge = false },
        new RankThreshold { rank = 6,  requiredRunScore = 15000, unlockedBadge = BadgeId.Move,      badgeName = "Move Badge",      description = "Raises base move pool (without Bide) up to 5.", easyStarterBadge = true },
        new RankThreshold { rank = 7,  requiredRunScore = 17500, unlockedBadge = BadgeId.Mage,      badgeName = "Mage Badge",      description = "20% chance to burn the next set of enemies after Ultimate.", easyStarterBadge = false },
        new RankThreshold { rank = 8,  requiredRunScore = 20000, unlockedBadge = BadgeId.Knight,    badgeName = "Knight Badge",    description = "Next set of enemies after Ultimate loses 15% HP.", easyStarterBadge = false },
        new RankThreshold { rank = 9,  requiredRunScore = 25000, unlockedBadge = BadgeId.Recovery,  badgeName = "Recovery Badge",  description = "Full HP & cure status automatically every 10 waves.", easyStarterBadge = true },
        new RankThreshold { rank = 10, requiredRunScore = 27500, unlockedBadge = BadgeId.Max,       badgeName = "Max Badge",       description = "Increases Boss Max HP.", easyStarterBadge = true },
        new RankThreshold { rank = 11, requiredRunScore = 30000, unlockedBadge = BadgeId.Haste,     badgeName = "Haste Badge",     description = "Shortens status effect duration on player by 1 turn.", easyStarterBadge = true },
        new RankThreshold { rank = 12, requiredRunScore = 37500, unlockedBadge = BadgeId.Extend,    badgeName = "Extend Badge",    description = "Extends status effect duration on enemies by 1 turn.", easyStarterBadge = true },
        new RankThreshold { rank = 13, requiredRunScore = 42000, unlockedBadge = BadgeId.Inflict,   badgeName = "Inflict Badge",   description = "Enemies can have Burn and Paralysis at the same time.", easyStarterBadge = false },
        new RankThreshold { rank = 14, requiredRunScore = 50000, unlockedBadge = BadgeId.Paralysis, badgeName = "Paralysis Badge", description = "Automatically bides when paralyzed.", easyStarterBadge = false },
        new RankThreshold { rank = 15, requiredRunScore = 65000, unlockedBadge = BadgeId.BideDef,   badgeName = "Bide Def Badge",  description = "Greatly increases Bide's defense shield.", easyStarterBadge = true },
        new RankThreshold { rank = 16, requiredRunScore = 80000, unlockedBadge = BadgeId.Supreme,   badgeName = "Supreme Badge",   description = "Max Bide power & unlocks Global Leaderboard.", easyStarterBadge = true } };

    public static int BestRunScore
    {
        get => PlayerPrefs.GetInt(BEST_RUN_SCORE_KEY, 0);
        private set => PlayerPrefs.SetInt(BEST_RUN_SCORE_KEY, value);
    }

    public static int CurrentRank
    {
        get => PlayerPrefs.GetInt(CURRENT_RANK_KEY, 0);
        private set => PlayerPrefs.SetInt(CURRENT_RANK_KEY, value);
    }

    public static bool IsGlobalLeaderboardUnlocked =>
        CurrentRank >= 16 || PlayerPrefs.GetInt(LEADERBOARD_UNLOCKED_KEY, 0) == 1;

    public static int ComputeRankForScore(int singleRunScore)
    {
        int achievedRank = 0;
        for (int i = 1; i < Ranks.Length; i++)
        {
            if (singleRunScore >= Ranks[i].requiredRunScore)
            {
                achievedRank = Ranks[i].rank;
            }
        }
        return achievedRank;
    }

    public static int GetScoreRequiredForRank(int rank)
    {
        if (rank <= 0) return 0;
        if (rank >= Ranks.Length) return Ranks[Ranks.Length - 1].requiredRunScore;
        return Ranks[rank].requiredRunScore;
    }
    public static bool TryGetRankInfo(BadgeId badgeId, out RankThreshold info)
{
    if (Ranks != null)
    {
        for (int i = 0; i < Ranks.Length; i++)
        {
            if (Ranks[i].unlockedBadge == badgeId)
            {
                info = Ranks[i];
                return true;
            }
        }
    }

    info = default;
    return false;
}

public static int GetRankForBadge(BadgeId badgeId)
{
    return TryGetRankInfo(badgeId, out RankThreshold info) ? info.rank : int.MaxValue;
}


    /// <summary>
    /// Evaluates a single finished match/run's score (non-accumulating across runs)
    /// and updates rank & newly unlocked badges if this run reached a higher rank.
    /// </summary>
    public static bool EvaluateRunScore(int runScore, out int previousRank, out int newRank, out List<BadgeId> newlyUnlockedBadges)
    {
        previousRank = CurrentRank;
        newlyUnlockedBadges = new List<BadgeId>();

        if (runScore > BestRunScore)
        {
            BestRunScore = runScore;
        }

        int candidateRank = ComputeRankForScore(runScore);
        newRank = Mathf.Max(previousRank, candidateRank);

        if (newRank > previousRank)
        {
            CurrentRank = newRank;
            for (int r = previousRank + 1; r <= newRank; r++)
            {
                if (r < Ranks.Length && Ranks[r].unlockedBadge != 0)
                {
                    BadgeId badge = Ranks[r].unlockedBadge;
                    SetBadgeUnlocked(badge, true);
                    // Default newly unlocked badges to enabled when earned
                    if (!PlayerPrefs.HasKey(GetEnabledKey(badge)))
                    {
                        SetBadgeEnabled(badge, true);
                    }
                    newlyUnlockedBadges.Add(badge);
                }
            }

            if (newRank >= 16)
            {
                PlayerPrefs.SetInt(LEADERBOARD_UNLOCKED_KEY, 1);
            }

            PlayerPrefs.Save();
            return true;
        }

        PlayerPrefs.Save();
        return false;
    }

    public static bool IsBadgeUnlocked(BadgeId badgeId)
{
    int requiredRank = GetRankForBadge(badgeId);
    return requiredRank != int.MaxValue && CurrentRank >= requiredRank;
}

    public static void SetBadgeUnlocked(BadgeId badge, bool unlocked)
    {
        PlayerPrefs.SetInt(GetUnlockedKey(badge), unlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool IsBadgeEnabled(BadgeId badge)
    {
        if (!IsBadgeUnlocked(badge)) return false;
        return PlayerPrefs.GetInt(GetEnabledKey(badge), 1) == 1;
    }

    public static void SetBadgeEnabled(BadgeId badge, bool enabled)
    {
        PlayerPrefs.SetInt(GetEnabledKey(badge), enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool IsActive(BadgeId badge)
    {
        return IsBadgeUnlocked(badge) && IsBadgeEnabled(badge);
    }

    public static bool HasAnyUnlockedBadge()
    {
        if (CurrentRank >= 1) return true;
        foreach (BadgeId id in Enum.GetValues(typeof(BadgeId)))
        {
            if (id != 0 && IsBadgeUnlocked(id)) return true;
        }
        return false;
    }

    private static string GetUnlockedKey(BadgeId badge) => $"BadgeUnlocked_{(int)badge}";
    private static string GetEnabledKey(BadgeId badge) => $"BadgeEnabled_{(int)badge}";
}