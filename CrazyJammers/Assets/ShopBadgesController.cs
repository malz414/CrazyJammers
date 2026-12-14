    using System;
    using Michsky.MUIP;
    using TMPro;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;


    public class ShopBadgesController : MonoBehaviour
    {
        [Serializable]
        public class BadgeSlotBinding
        {
            public BadgeId badgeId;
            [Tooltip("Drag each badge row GameObject here (e.g. SurvivalBadgePanel, DropBadgePanel1Group, etc.).")]
            public GameObject rowRoot;
        }

        [Header("Shop Tab Panels")]
        [SerializeField] private GameObject itemDetailedPanel;
        [SerializeField] private GameObject badgesDetailedPanel;
        [SerializeField] private GameObject preBadgeUnlockUIGroup;
        [SerializeField] private GameObject postBadgeUnlockUIGroup;

        [Header("Badge Hover Description UI")]
        [SerializeField] private TextMeshProUGUI badgeNameText;
        [SerializeField] private TextMeshProUGUI badgeDescriptionText;
        [SerializeField] private bool syncSlotOrderFromRanks = true;

        [Header("Active Badge Rows in Inspector")]
        [SerializeField] private BadgeSlotBinding[] badgeSlots = new BadgeSlotBinding[]
        {
            new BadgeSlotBinding { badgeId = BadgeId.Survival },
            new BadgeSlotBinding { badgeId = BadgeId.MaxHp },
            new BadgeSlotBinding { badgeId = BadgeId.Bide },
            new BadgeSlotBinding { badgeId = BadgeId.Move },
            new BadgeSlotBinding { badgeId = BadgeId.Cleric }
        };

        private void Start()
        {
            if (EndlessRankData.CurrentRank == 0 && PlayerPrefs.GetInt("EndlessHighScore", 0) >= 2000)
            {
                EndlessRankData.EvaluateRunScore(PlayerPrefs.GetInt("EndlessHighScore", 0), out _, out _, out _);
            }

            RefreshPrePostMenuGroups();
            InitializeBadgeSlots();
            ClearBadgeDescription();
            ShowItemsPanel();
        }

        private bool IsBadgeEffectivelyUnlocked(BadgeId badgeId)
        {
            if (EndlessRankData.GetRankForBadge(badgeId) == 1 && EndlessRankData.HasAnyUnlockedBadge())
            {
                return true;
            }

            return EndlessRankData.IsBadgeUnlocked(badgeId);
        }

        public void RefreshPrePostMenuGroups()
        {
            bool unlockedBadges = EndlessRankData.HasAnyUnlockedBadge();
            if (postBadgeUnlockUIGroup != null) postBadgeUnlockUIGroup.SetActive(unlockedBadges);
            if (preBadgeUnlockUIGroup != null) preBadgeUnlockUIGroup.SetActive(!unlockedBadges);
        }

        public void ShowItemsPanel()
        {
            if (itemDetailedPanel != null) itemDetailedPanel.SetActive(true);
            if (badgesDetailedPanel != null) badgesDetailedPanel.SetActive(false);
        }

        public void ShowBadgesPanel()
        {
            if (itemDetailedPanel != null) itemDetailedPanel.SetActive(false);
            if (badgesDetailedPanel != null) badgesDetailedPanel.SetActive(true);
            RefreshAllBadgeSlots();
            ClearBadgeDescription();
        }

        private void InitializeBadgeSlots()
{
    for (int i = 0; i < badgeSlots.Length; i++)
    {
        var slot = badgeSlots[i];
        if (slot == null || slot.rowRoot == null) continue;

        if (syncSlotOrderFromRanks && EndlessRankData.Ranks != null && (i + 1) < EndlessRankData.Ranks.Length)
        {
            RankThreshold rankInfo = EndlessRankData.Ranks[i + 1];
            slot.badgeId = rankInfo.unlockedBadge;

            Transform labelTf = slot.rowRoot.transform.Find("BadgeNameLabel");
            if (labelTf == null && slot.rowRoot.transform.childCount > 0)
            {
                labelTf = slot.rowRoot.transform.GetChild(0).Find("BadgeNameLabel");
            }
            if (labelTf != null)
            {
                TextMeshProUGUI labelText = labelTf.GetComponent<TextMeshProUGUI>();
                if (labelText != null) labelText.text = rankInfo.badgeName;
            }
        }

        EventTrigger trigger = slot.rowRoot.GetComponent<EventTrigger>();
        if (trigger == null) trigger = slot.rowRoot.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        BadgeId capturedId = slot.badgeId;

        EventTrigger.Entry enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enterEntry.callback.AddListener((_) => ShowBadgeDescription(capturedId));
        trigger.triggers.Add(enterEntry);

        EventTrigger.Entry exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exitEntry.callback.AddListener((_) => ClearBadgeDescription());
        trigger.triggers.Add(exitEntry);
    }

    RefreshAllBadgeSlots();
}

        public void RefreshAllBadgeSlots()
        {
            foreach (var slot in badgeSlots)
            {
                if (slot == null || slot.rowRoot == null) continue;

                Transform root = slot.rowRoot.transform;
                bool unlocked = IsBadgeEffectivelyUnlocked(slot.badgeId);

                // Only swap Child(0) / Child(1) if this row actually uses Unlocked + Locked panels
                // (SurvivalBadgePanel has BadgeNameLabel + Switch directly, so skip swapping its children)
                bool hasSeparateLockPanels = root.childCount >= 2 && root.GetChild(1).GetComponent<SwitchManager>() == null;

                if (hasSeparateLockPanels)
                {
                    root.GetChild(0).gameObject.SetActive(unlocked);  // UnlockedBadgePanel
                    root.GetChild(1).gameObject.SetActive(!unlocked); // LockedBadgePanel
                }
                else
                {
                    slot.rowRoot.SetActive(unlocked);
                }

                SwitchManager switchManager = slot.rowRoot.GetComponentInChildren<SwitchManager>(true);
                if (switchManager != null)
                {
                    BadgeId capturedId = slot.badgeId;

                    switchManager.onValueChanged.RemoveAllListeners();
                    switchManager.isOn = unlocked && EndlessRankData.IsBadgeEnabled(capturedId);
                    switchManager.UpdateUI();

                    switchManager.onValueChanged.AddListener((isOn) =>
                    {
                        if (!IsBadgeEffectivelyUnlocked(capturedId)) return;
                        EndlessRankData.SetBadgeEnabled(capturedId, isOn);
                        Debug.Log($"[BadgeUI] {capturedId} set to {isOn}");
                    });
                }
            }
        }

        private void UpdateSwitchVisual(GameObject switchObj, bool isEnabled)
        {
            if (switchObj == null) return;

            // Supports UIManagerSwitch if present, or tints the graphic as fallback
            Component uiSwitch = switchObj.GetComponent("UIManagerSwitch");
            if (uiSwitch != null)
            {
                var prop = uiSwitch.GetType().GetProperty("isOn") ?? uiSwitch.GetType().GetProperty("IsOn");
                if (prop != null && prop.CanWrite)
                {
                    prop.SetValue(uiSwitch, isEnabled);
                }
            }

            Graphic graphic = switchObj.GetComponentInChildren<Graphic>();
            if (graphic != null)
            {
                graphic.color = isEnabled ? Color.white : new Color(0.65f, 0.65f, 0.65f, 1f);
            }
        }

        public void ShowBadgeDescription(BadgeId badgeId)
{
    if (!EndlessRankData.TryGetRankInfo(badgeId, out RankThreshold info))
    {
        ClearBadgeDescription();
        return;
    }

    bool unlocked = IsBadgeEffectivelyUnlocked(badgeId);

    if (!unlocked)
    {
        if (badgeNameText != null) badgeNameText.text = "??????";
        if (badgeDescriptionText != null)
            badgeDescriptionText.text = $"Not Yet Unlocked (Reach Rank {info.rank} - {info.requiredRunScore} Score)";
        return;
    }

    if (badgeNameText != null) badgeNameText.text = info.badgeName;
    if (badgeDescriptionText != null) badgeDescriptionText.text = info.description;
}

        public void ClearBadgeDescription()
        {
            if (badgeNameText != null) badgeNameText.text = "";
            if (badgeDescriptionText != null) badgeDescriptionText.text = "Hover over a badge to view its effect.";
        }
    }