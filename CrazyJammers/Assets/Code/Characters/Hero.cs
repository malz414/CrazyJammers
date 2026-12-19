using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Hero : Character
{
    public CombinedAttackSO currentAttack;
    public List<AttackSO> allAttacks;
    public float bideLevel = 1.0f;
    public float bideLevelBase = 1.0f;
    public int bideUses = 0; 
    public bool dead = false;
    public float originalY;
    public Coroutine lerpCoroutine;
    
    public Vector3 startPosition;
    public Quaternion startRotation;
    private bool surviveBadgeTriggeredLastTime = false;
    [SerializeField] private float attackResetDelay = 0.85f;
[SerializeField] private float hitResetDelay = 0.45f;
[SerializeField] private float standardDeathYOffset = -1f;
[SerializeField] private float endlessDeathYOffset = 0f;
[SerializeField] private Vector3 endlessDeathPositionOffset = Vector3.zero;
[HideInInspector] public float activeCoverageShield = 0f;
[HideInInspector] public int activeCoverageEvades = 0;
private bool enduredLastLethalHit = false;

private Coroutine resetTransformCoroutine;
private bool anchorInitialized = false;
  
    protected override void Start()
{
    base.Start();
    if (!anchorInitialized)
    {
        SetAnchorTransform(transform.position, transform.rotation);
    }
    allAttacks = new List<AttackSO>();
}

public void SetAnchorTransform(Vector3 position, Quaternion rotation)
{
    startPosition = position;
    startRotation = rotation;
    originalY = position.y;
    anchorInitialized = true;
    activeCoverageShield = 0f;
    activeCoverageEvades = 0;
    enduredLastLethalHit = false;
}

public override void DoAttackAnimation()
{
    base.DoAttackAnimation();
    RequestResetTransform(attackResetDelay);
}

public override void DoHitAnimation()
{
    base.DoHitAnimation();
    if (!dead && currentHealth > 0)
    {
        RequestResetTransform(hitResetDelay);
    }
}
public override void TakeDamage(int damage)
{
    if (activeCoverageShield > 0f && damage > 0)
    {
        damage = Mathf.RoundToInt(damage * Mathf.Clamp01(1f - activeCoverageShield));
    }

    base.TakeDamage(damage);
}

public void RequestResetTransform(float delay)
{
    if (dead || !gameObject.activeInHierarchy) return;

    if (resetTransformCoroutine != null)
    {
        StopCoroutine(resetTransformCoroutine);
    }

    resetTransformCoroutine = StartCoroutine(ResetTransformRoutine(delay));
}

protected override void Die()
{
    dead = true;

    if (resetTransformCoroutine != null)
    {
        StopCoroutine(resetTransformCoroutine);
        resetTransformCoroutine = null;
    }

    if (lerpCoroutine != null)
    {
        StopCoroutine(lerpCoroutine);
        lerpCoroutine = null;
    }

    bool isEndless = TurnManager.Instance != null && TurnManager.Instance.currentGameMode == TurnManager.GameMode.Endless;

    if (isEndless)
    {
        Vector3 groundedPos = startPosition + endlessDeathPositionOffset;
        transform.position = groundedPos;
        transform.rotation = startRotation;

        if (!Mathf.Approximately(endlessDeathYOffset, 0f))
        {
            lerpCoroutine = StartCoroutine(LerpYPosition(groundedPos.y, groundedPos.y + endlessDeathYOffset, .5f, .5f));
        }
    }
    else
    {
        transform.position = new Vector3(transform.position.x, originalY, transform.position.z);
        lerpCoroutine = StartCoroutine(LerpYPosition(originalY, originalY + standardDeathYOffset, .5f, .5f));
    }

    TurnManager.Instance.EndGame(false);
}

public IEnumerator ResetTransformRoutine(float delay)
{
    if (delay > 0f)
    {
        yield return new WaitForSeconds(delay);
    }

    if (dead) yield break;

    float time = 0f;
    float duration = 0.25f;
    Vector3 currentPos = transform.position;
    Quaternion currentRot = transform.rotation;

    while (time < duration)
    {
        if (dead) yield break;

        float t = time / duration;
        transform.position = Vector3.Lerp(currentPos, startPosition, t);
        transform.rotation = Quaternion.Lerp(currentRot, startRotation, t);
        time += Time.deltaTime;
        yield return null;
    }

    transform.position = startPosition;
    transform.rotation = startRotation;
    resetTransformCoroutine = null;
}
    public void CombineAttacks(AttackSO attack1, AttackSO attack2)
    {
        currentAttack.Combine(attack1, attack2);
    }

    public void RemoveHeroBurns()
    {
        this.burning = 0;
        if (burnIcon != null) burnIcon.SetActive(false);
    }

    public void RemoveHeroParalysis()
    {
        paralysisEffect = null;  
    }
    
    public int GetParalysisTurnsRemaining()
    {
        return paralysisEffect != null ? paralysisEffect.TurnsRemaining : 0;
    }

    public bool UseBide()
    {
        int maxBideUses = EndlessRankData.IsActive(BadgeId.Bide) ? 3 : 2;
        if (bideUses < maxBideUses)
        {
            bideLevel += EndlessRankData.IsActive(BadgeId.Bide) ? 1.0f : 0.5f;
            bideUses++;
            return true;
        }
        return false;
    }
    protected override bool TryPreventLethalDamage()
{
    if (enduredLastLethalHit)
    {
        enduredLastLethalHit = false;
        return false;
    }

    bool isEndless = TurnManager.Instance != null &&
                     TurnManager.Instance.currentGameMode == TurnManager.GameMode.Endless;

    float ritualChance = RitualData.GetEnduranceSurviveChance(isEndless);
    float badgeChance = EndlessRankData.IsActive(BadgeId.Survival) ? 0.15f : 0f;
    float surviveChance = Mathf.Max(ritualChance, badgeChance);

    if (surviveChance > 0f && UnityEngine.Random.value <= surviveChance)
    {
        currentHealth = 1;
        enduredLastLethalHit = true;
        Debug.Log($"[Endurance/Survival] Boss endured a lethal hit with 1 HP! (Chance: {surviveChance * 100f}%)");
        return true;
    }

    return false;
}

    public int GetDamage()
    {
        if (currentAttack != null)
        {
            return currentAttack.GetDamage();
        }
        return 0;
    }
    

    public IEnumerator LerpYPosition(float fromY, float toY, float duration, float delay)
    {
        yield return new WaitForSeconds(delay);

        float time = 0f;
        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(startPos.x, toY, startPos.z);

        while (time < duration)
        {
            transform.position = Vector3.Lerp(startPos, endPos, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos;
    }
}