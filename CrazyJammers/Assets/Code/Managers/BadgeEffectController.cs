using UnityEngine;
using Code.Utility.Events;
public class BadgeEffectController : MonoBehaviour
{
    public static BadgeEffectController Instance { get; private set; }

    [Header("Starter Badge Tuning")]
    [Range(0f, 1f)] public float clericHealPercent = 0.20f;
    [Range(0f, 1f)] public float maxBadgeBonusHpPercent = 0.25f;
    public int moveBadgePoolCap = 5;
    public int defaultMovePoolCap = 4;
    public float bideDefBadgeMultiplier = 0.70f; // Lower multiplier = stronger damage reduction
    public float supremeBidePowerBonus = 0.5f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public int GetMovePoolLimit()
    {
        return EndlessRankData.IsActive(BadgeId.Move) ? moveBadgePoolCap : defaultMovePoolCap;
    }

    public void ApplyClericUltimateHeal(Hero hero, CharacterStatusUpdateEvent statusEvent)
    {
        if (hero == null || !EndlessRankData.IsActive(BadgeId.Cleric)) return;

        int healAmount = Mathf.Max(1, Mathf.RoundToInt(hero.maxHealth * clericHealPercent));
        hero.currentHealth = Mathf.Min(hero.maxHealth, hero.currentHealth + healAmount);
        if (statusEvent != null) EventBus.Publish(statusEvent);
    }

    public void ApplyMaxHpBadge(Hero hero)
    {
        if (hero == null || !EndlessRankData.IsActive(BadgeId.Max)) return;

        int bonus = Mathf.RoundToInt(hero.maxHealth * maxBadgeBonusHpPercent);
        hero.maxHealth += bonus;
        hero.currentHealth = hero.maxHealth;
    }

    public void ApplyEveryTenWavesRecovery(Hero hero, int waveNumber, CharacterStatusUpdateEvent statusEvent)
    {
        if (hero == null || waveNumber <= 0 || waveNumber % 10 != 0) return;
        if (!EndlessRankData.IsActive(BadgeId.Recovery)) return;

        hero.currentHealth = hero.maxHealth;
        hero.RemoveBurns();
        hero.RemoveParalysis();
        hero.RemoveHeroBurns();
        hero.RemoveHeroParalysis();
        if (statusEvent != null) EventBus.Publish(statusEvent);
    }

    public int AdjustStatusDurationForHero(int baseDuration)
    {
        int duration = baseDuration;
        if (EndlessRankData.IsActive(BadgeId.Haste))
        {
            duration = Mathf.Max(1, duration - 1);
        }
        return duration;
    }

    public int AdjustStatusDurationForEnemy(int baseDuration)
    {
        int duration = baseDuration;
        if (EndlessRankData.IsActive(BadgeId.Extend))
        {
            duration = Mathf.Max(1, duration + 1);
        }
        return duration;
    }

    public void ApplyBideBadgesToHero(Hero hero)
    {
        if (hero == null) return;

        if (EndlessRankData.IsActive(BadgeId.BideDef))
        {
            hero.bideDefenseMultiplier = Mathf.Min(hero.bideDefenseMultiplier, bideDefBadgeMultiplier);
        }

        if (EndlessRankData.IsActive(BadgeId.Supreme))
        {
            hero.bideLevel += supremeBidePowerBonus;
        }
    }
}