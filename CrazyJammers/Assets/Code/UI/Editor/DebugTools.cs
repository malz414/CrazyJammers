#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
#if USE_CRAZYGAMES
using CrazyGames;
#endif

public static class DebugTools
{
    [MenuItem("Debug Tools/Endless Mode/Lock (Disable)")]
    public static void LockEndlessMode()
    {
        EndlessShopData.IsEndlessUnlocked = false;
        EndlessShopData.HasShownEndlessUnlockNotif = false;
        Debug.Log("[DebugTools] Endless Mode LOCKED (Disabled).");
    }

    [MenuItem("Debug Tools/Endless Mode/Unlock (Enable & Reset Popup)")]
    public static void UnlockEndlessMode()
    {
        EndlessShopData.IsEndlessUnlocked = true;
        EndlessShopData.HasShownEndlessUnlockNotif = false;
        Debug.Log("[DebugTools] Endless Mode UNLOCKED and popup flag reset.");
    }

    [MenuItem("Debug Tools/Shop Mode/Lock (Disable)")]
    public static void LockShopMode()
    {
        EndlessShopData.IsShopUnlocked = false;
        EndlessShopData.HasShownShopUnlockNotif = false;
        Debug.Log("[DebugTools] Shop Mode LOCKED (Disabled).");
    }

    [MenuItem("Debug Tools/Shop Mode/Unlock (Enable & Reset Popup)")]
    public static void UnlockShopMode()
    {
        EndlessShopData.IsShopUnlocked = true;
        EndlessShopData.HasShownShopUnlockNotif = false;
        Debug.Log("[DebugTools] Shop Mode UNLOCKED and popup flag reset.");
    }

    [MenuItem("Debug Tools/Badges/Unlock All Badges")]
    public static void UnlockAllBadges()
    {
        int maxScore = GetMaxRankRequiredScore();

        if (PlayerPrefs.GetInt("EndlessHighScore", 0) < maxScore)
        {
            PlayerPrefs.SetInt("EndlessHighScore", maxScore);
        }

        EndlessRankData.EvaluateRunScore(maxScore, out int prevRank, out int newRank, out _);
        PlayerPrefs.Save();

        RefreshShopBadgesUIIfPlaying();
        Debug.Log($"[DebugTools] All Badges UNLOCKED (Rank {prevRank} -> {newRank}, Score={maxScore}).");
    }

    [MenuItem("Debug Tools/Badges/Unlock & Enable All Badges")]
    public static void UnlockAndEnableAllBadges()
    {
        UnlockAllBadges();

        if (EndlessRankData.Ranks != null)
        {
            foreach (var rankInfo in EndlessRankData.Ranks)
            {
                if (rankInfo.unlockedBadge != 0)
                {
                    EndlessRankData.SetBadgeEnabled(rankInfo.unlockedBadge, true);
                }
            }
        }

        PlayerPrefs.Save();
        RefreshShopBadgesUIIfPlaying();
        Debug.Log("[DebugTools] All Badges UNLOCKED and ENABLED.");
    }

    [MenuItem("Debug Tools/Badges/Lock All Badges (Reset Rank)")]
    public static void LockAllBadges()
    {
        if (EndlessRankData.Ranks != null)
        {
            foreach (var rankInfo in EndlessRankData.Ranks)
            {
                if (rankInfo.unlockedBadge != 0)
                {
                    EndlessRankData.SetBadgeEnabled(rankInfo.unlockedBadge, false);
                }
            }
        }

        PlayerPrefs.DeleteKey("EndlessCurrentRank");
        PlayerPrefs.DeleteKey("EndlessBestRunScore");
        PlayerPrefs.DeleteKey("GlobalLeaderboardUnlocked");
        PlayerPrefs.DeleteKey("EndlessHighScore");
        PlayerPrefs.Save();

        RefreshShopBadgesUIIfPlaying();
        Debug.Log($"[DebugTools] All Badges LOCKED (CurrentRank={EndlessRankData.CurrentRank}).");
    }
    [MenuItem("Debug Tools/Rituals/Reset All Rituals")]
public static void ResetAllRituals()
{
    RitualData.ResetAllRituals();
    Debug.Log("[DebugTools] All Rituals reset to Level 0.");
}

    [MenuItem("Debug Tools/Wipe ALL Save Data (Hard Reset)")]
    public static void WipeAllPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        ResetAllRituals();
        PlayerPrefs.DeleteKey("FirstEndlessIntroShown");
        PlayerPrefs.DeleteKey("EndlessModeUnlocked");
        PlayerPrefs.DeleteKey("FirstEndlessNotifShown");
        PlayerPrefs.DeleteKey("ShopUnlocked");
        PlayerPrefs.DeleteKey("FirstShopNotifShown");
        PlayerPrefs.DeleteKey("SavedLevel");
        PlayerPrefs.Save();

#if USE_CRAZYGAMES
        if (CrazySDK.IsAvailable)
        {
            CrazySDK.Data.DeleteAll();
        }
#endif

        RefreshShopBadgesUIIfPlaying();
        Debug.Log($"[DebugTools] Hard Reset Complete -> IsEndlessUnlocked={EndlessShopData.IsEndlessUnlocked} | HasShownEndlessNotif={EndlessShopData.HasShownEndlessUnlockNotif} | IsShopUnlocked={EndlessShopData.IsShopUnlocked}");
    }

    private static int GetMaxRankRequiredScore()
    {
        int maxScore = 80000;
        if (EndlessRankData.Ranks != null && EndlessRankData.Ranks.Length > 0)
        {
            foreach (var rankInfo in EndlessRankData.Ranks)
            {
                if (rankInfo.requiredRunScore > maxScore)
                {
                    maxScore = rankInfo.requiredRunScore;
                }
            }
        }
        return maxScore;
    }

    private static void RefreshShopBadgesUIIfPlaying()
    {
        if (!Application.isPlaying) return;

#if UNITY_2023_1_OR_NEWER
        ShopBadgesController controller = Object.FindFirstObjectByType<ShopBadgesController>();
#else
        ShopBadgesController controller = Object.FindObjectOfType<ShopBadgesController>();
#endif

        if (controller != null)
        {
            controller.RefreshPrePostMenuGroups();
            controller.RefreshAllBadgeSlots();
        }
    }
}
#endif