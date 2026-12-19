using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;
using EasyTransition;
using System.Collections.Generic;
public class RitualsUIController : MonoBehaviour
{
    [Serializable]
    public class RitualRowUI
    {
        public RitualId ritualId;
        public GameObject rowObject;
        public TextMeshProUGUI levelCountText;
    }

    [Serializable]
    public class BulletSlotUI
    {
        public GameObject groupRoot;
        public GameObject unlockedObject;
        public GameObject lockedObject;
        public TextMeshProUGUI unlockedText;
        public TextMeshProUGUI lockedText;
    }

    [Serializable]
    public class OfferingSlotUI
    {
        public GameObject itemRoot;
        public TextMeshProUGUI itemNameText;
        public TextMeshProUGUI itemAmountText;
    }

    [Header("Ritual Category Rows")]
    [SerializeField] private RitualRowUI[] ritualRows;
    [SerializeField] private GameObject summonsButtonGroup;
    [SerializeField] private GameObject lockedPanelGroup;

    [Header("Effects Panel")]
    [SerializeField] private BulletSlotUI[] bulletSlots = new BulletSlotUI[3];
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TextMeshProUGUI upgradeButtonText;

    [Header("Required Offerings Panel")]
    [SerializeField] private OfferingSlotUI[] offeringSlots = new OfferingSlotUI[4];

    [Header("Navigation")]
    [SerializeField] private Button nextMatchButton;
    [SerializeField] private Button titleScreenButton;
    [SerializeField] private TransitionSettings sequenceTransition;

    private RitualId? selectedRitual = null;

    private void Awake()
    {
        AutoBindFromPrefabHierarchy();
    }

    private void Start()
    {
        BindButtonsAndHovers();
        RefreshAllUI();
        ClearDetailsPanel();
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current == null)
            {
                Debug.LogError("[RitualUI Diagnostic] No active EventSystem in scene!");
                return;
            }

            if (EventSystem.current.currentInputModule == null)
            {
                Debug.LogError($"[RitualUI Diagnostic] EventSystem on '{EventSystem.current.gameObject.name}' has NO Input Module! Add StandaloneInputModule or InputSystemUIInputModule.");
                return;
            }

            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count == 0)
            {
                Debug.Log("[RitualUI Diagnostic] Left-click hit NOTHING (check GraphicRaycaster and Raycast Target).");
            }
            else
            {
                string hitList = "";
                for (int i = 0; i < results.Count; i++)
                {
                    hitList += $"\n  [{i}] {results[i].gameObject.name} (Canvas: {results[i].module?.gameObject.name})";
                }
                Debug.Log($"[RitualUI Diagnostic] Left-click hit {results.Count} UI object(s):{hitList}");
            }
        }
    }

    private void AutoBindFromPrefabHierarchy()
    {
        Transform section = transform.Find("RitualsSectionGroup");
        Transform panelGroup = section != null ? section.Find("Rituals Panel Group") : transform.Find("Rituals Panel Group");

        if (panelGroup != null)
        {
            if (summonsButtonGroup == null)
                summonsButtonGroup = panelGroup.Find("SummonsButtonGroup")?.gameObject;
            if (lockedPanelGroup == null)
                lockedPanelGroup = panelGroup.Find("LockedPanelGroup")?.gameObject;

            if (ritualRows == null || ritualRows.Length == 0)
            {
                ritualRows = new RitualRowUI[]
                {
                    BuildRow(RitualId.Endurance, panelGroup.Find("RitualsButtonGroup")),
                    BuildRow(RitualId.Coverage, panelGroup.Find("CoverageButtonGroup")),
                    BuildRow(RitualId.AilmentPrevention, panelGroup.Find("AilementButtonGroup")),
                    BuildRow(RitualId.Blessings, panelGroup.Find("BlessingsButtonGroup")),
                    BuildRow(RitualId.Summons, panelGroup.Find("SummonsButtonGroup"))
                };
            }
        }

        Transform effectsPanel = transform.Find("Effects Panel") ?? section?.Find("Effects Panel");
        if (effectsPanel != null)
        {
            if (upgradeButton == null)
                upgradeButton = effectsPanel.Find("UpgradeButton")?.GetComponent<Button>();
            if (upgradeButtonText == null && upgradeButton != null)
                upgradeButtonText = upgradeButton.GetComponentInChildren<TextMeshProUGUI>(true);

            AutoBindBullet(0, effectsPanel.Find("BulletPoint1Group"), "BulletPoint1(Unlocked)", "BulletPoint1 (Locked)");
            AutoBindBullet(1, effectsPanel.Find("BulletPoint2Group"), "BulletPoint2 (Unlocked)", "BulletPoint2 (Locked)");
            AutoBindBullet(2, effectsPanel.Find("BulletPoint3Group"), "BulletPoint3 (Unlocked)", "BulletPoint3 (Locked)");
        }

        Transform itemGroup = transform.Find("RequiredOfferings/Item Group") ?? section?.Find("RequiredOfferings/Item Group");
        if (itemGroup != null)
        {
            for (int i = 0; i < 4; i++)
            {
                Transform itemTf = itemGroup.Find($"Item{i + 1}");
                if (itemTf == null) continue;
                if (offeringSlots[i] == null) offeringSlots[i] = new OfferingSlotUI();
                if (offeringSlots[i].itemRoot == null) offeringSlots[i].itemRoot = itemTf.gameObject;
                if (offeringSlots[i].itemNameText == null)
                    offeringSlots[i].itemNameText = itemTf.Find("Item Name Text")?.GetComponent<TextMeshProUGUI>();
                if (offeringSlots[i].itemAmountText == null)
                    offeringSlots[i].itemAmountText = itemTf.Find("ItemAmount Text")?.GetComponent<TextMeshProUGUI>();
            }
        }

        Transform navGroup = transform.Find("Post-Badge Unlock UI Group") ?? section?.Find("Post-Badge Unlock UI Group");
        if (navGroup != null)
        {
            if (nextMatchButton == null) nextMatchButton = navGroup.Find("NextMatch")?.GetComponent<Button>();
            if (titleScreenButton == null) titleScreenButton = navGroup.Find("TitleScreen")?.GetComponent<Button>();
        }
    }

    private RitualRowUI BuildRow(RitualId id, Transform rowTf)
    {
        return new RitualRowUI
        {
            ritualId = id,
            rowObject = rowTf != null ? rowTf.gameObject : null,
            levelCountText = rowTf != null ? rowTf.Find("LevelCount")?.GetComponent<TextMeshProUGUI>() : null
        };
    }

    private void AutoBindBullet(int index, Transform groupTf, string unlockedName, string lockedName)
    {
        if (groupTf == null || index >= bulletSlots.Length) return;
        if (bulletSlots[index] == null) bulletSlots[index] = new BulletSlotUI();

        var slot = bulletSlots[index];
        if (slot.groupRoot == null) slot.groupRoot = groupTf.gameObject;
        if (slot.unlockedObject == null) slot.unlockedObject = groupTf.Find(unlockedName)?.gameObject;
        if (slot.lockedObject == null) slot.lockedObject = groupTf.Find(lockedName)?.gameObject;
        if (slot.unlockedText == null && slot.unlockedObject != null)
            slot.unlockedText = slot.unlockedObject.GetComponent<TextMeshProUGUI>();
        if (slot.lockedText == null && slot.lockedObject != null)
            slot.lockedText = slot.lockedObject.GetComponent<TextMeshProUGUI>();
    }

    private void BindButtonsAndHovers()
    {
        if (ritualRows != null)
        {
            foreach (var row in ritualRows)
            {
                if (row == null || row.rowObject == null) continue;
                RitualId capturedId = row.ritualId;

                Button btn = row.rowObject.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => SelectRitual(capturedId));
                }

                EventTrigger trigger = row.rowObject.GetComponent<EventTrigger>();
                if (trigger == null) trigger = row.rowObject.AddComponent<EventTrigger>();
                trigger.triggers.Clear();

                EventTrigger.Entry hoverEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                hoverEntry.callback.AddListener((_) => PreviewRitual(capturedId));
                trigger.triggers.Add(hoverEntry);

                EventTrigger.Entry clickEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
                clickEntry.callback.AddListener((_) => SelectRitual(capturedId));
                trigger.triggers.Add(clickEntry);

                EventTrigger.Entry exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
                exitEntry.callback.AddListener((_) =>
                {
                    if (selectedRitual.HasValue)
                        PreviewRitual(selectedRitual.Value);
                    else
                        ClearDetailsPanel();
                });
                trigger.triggers.Add(exitEntry);
            }
        }

        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }

        if (nextMatchButton != null)
        {
            nextMatchButton.onClick.RemoveAllListeners();
            nextMatchButton.onClick.AddListener(OnNextMatchClicked);
        }

        if (titleScreenButton != null)
        {
            titleScreenButton.onClick.RemoveAllListeners();
            titleScreenButton.onClick.AddListener(OnTitleScreenClicked);
        }
    }

public void ClearDetailsPanel()
    {
        if (bulletSlots != null)
        {
            for (int i = 0; i < bulletSlots.Length; i++)
            {
                var slot = bulletSlots[i];
                if (slot == null) continue;
                if (slot.groupRoot != null) slot.groupRoot.SetActive(false);
                if (slot.unlockedText != null) slot.unlockedText.text = string.Empty;
                if (slot.lockedText != null) slot.lockedText.text = string.Empty;
            }
        }

        if (offeringSlots != null)
        {
            for (int i = 0; i < offeringSlots.Length; i++)
            {
                var slot = offeringSlots[i];
                if (slot != null && slot.itemRoot != null) slot.itemRoot.SetActive(false);
            }
        }

        if (upgradeButton != null) upgradeButton.interactable = false;
        if (upgradeButtonText != null) upgradeButtonText.text = "Upgrade";
    }

    public void RefreshAllUI()
    {
        bool summonsUnlocked = RitualData.IsSummonsUnlocked;
        if (summonsButtonGroup != null) summonsButtonGroup.SetActive(summonsUnlocked);
        if (lockedPanelGroup != null) lockedPanelGroup.SetActive(!summonsUnlocked);

        if (ritualRows != null)
        {
            foreach (var row in ritualRows)
            {
                if (row == null || row.levelCountText == null) continue;
                row.levelCountText.text = RitualData.GetLevel(row.ritualId).ToString();
            }
        }

        if (selectedRitual.HasValue)
            PreviewRitual(selectedRitual.Value);
        else
            ClearDetailsPanel();
    }

    public void OnUpgradeClicked()
    {
        if (!selectedRitual.HasValue) return;

        if (RitualData.TryUpgrade(selectedRitual.Value))
        {
            RefreshAllUI();
        }
    }
    public void SelectRitual(RitualId id)
    {
        if (id == RitualId.Summons && !RitualData.IsSummonsUnlocked) return;
        selectedRitual = id;
        PreviewRitual(id);
    }

    private void PreviewRitual(RitualId id)
    {
        if (id == RitualId.Summons && !RitualData.IsSummonsUnlocked) return;

        int currentLevel = RitualData.GetLevel(id);
        int bulletCount = RitualData.GetBulletCount(id);

        for (int i = 0; i < bulletSlots.Length; i++)
        {
            var slot = bulletSlots[i];
            if (slot == null) continue;
            if (slot.unlockedText != null) slot.unlockedText.text = string.Empty;
            if (slot.lockedText != null) slot.lockedText.text = string.Empty;

            if (i >= bulletCount)
            {
                slot.groupRoot.SetActive(false);
                continue;
            }

            slot.groupRoot.SetActive(true);
            RitualData.GetBulletState(id, currentLevel, i, out bool unlocked, out string desc);

            if (slot.unlockedObject != null) slot.unlockedObject.SetActive(unlocked);
            if (slot.lockedObject != null) slot.lockedObject.SetActive(!unlocked);

            if (unlocked && slot.unlockedText != null) slot.unlockedText.text = desc;
            if (!unlocked && slot.lockedText != null) slot.lockedText.text = desc;
        }

        bool canUpgrade = RitualData.CanUpgrade(id);
        int nextLevel = currentLevel + 1;
        RitualOffering[] offerings = nextLevel <= RitualData.MAX_LEVEL
            ? RitualData.GetOfferingsForLevel(id, nextLevel)
            : Array.Empty<RitualOffering>();

        for (int i = 0; i < offeringSlots.Length; i++)
        {
            var slot = offeringSlots[i];
            if (slot == null || slot.itemRoot == null) continue;

            if (i < offerings.Length)
            {
                slot.itemRoot.SetActive(true);
                if (slot.itemNameText != null) slot.itemNameText.text = offerings[i].itemName;
                if (slot.itemAmountText != null) slot.itemAmountText.text = $"x{offerings[i].amount}";
            }
            else
            {
                slot.itemRoot.SetActive(false);
            }
        }

        if (upgradeButton != null)
        {
            upgradeButton.interactable = canUpgrade;
        }

        if (upgradeButtonText != null)
        {
            if (currentLevel >= RitualData.MAX_LEVEL)
                upgradeButtonText.text = "Max Level";
            else if (canUpgrade)
                upgradeButtonText.text = "Upgrade";
            else
                upgradeButtonText.text = "Upgraded";
        }
    }

    
    public void OnNextMatchClicked()
    {
        // Auto-complete any unperformed rituals for this match tier before moving on
        RitualData.AutoCompletePendingRituals();

        string nextScene = RitualData.GetNextMatchSceneName();
        PlayerPrefs.SetString("SavedLevel", nextScene);
        PlayerPrefs.Save();

        LoadSceneWithTransition(nextScene);
    }

    public void OnTitleScreenClicked()
    {
        LoadSceneWithTransition("MainMenu");
    }

    private void LoadSceneWithTransition(string sceneName)
    {
        if (TransitionManager.Instance() != null && sequenceTransition != null)
            TransitionManager.Instance().Transition(sceneName, sequenceTransition, 0f);
        else
            SceneManager.LoadScene(sceneName);
    }
}