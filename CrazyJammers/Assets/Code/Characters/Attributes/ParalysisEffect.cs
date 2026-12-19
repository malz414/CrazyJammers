using UnityEngine;

public class ParalysisEffect
{
    public int TurnsRemaining => turnsRemaining;
    public bool IsActivatedThisTurn => isActivatedThisTurn;
    public bool hasHadFirstTurnCheck = false;

    private int turnsRemaining;
    private bool isActivatedThisTurn;

    private const float PARALYSIS_EFFECT_CHANCE = 0.40f;
    private const float PARALYSIS_EFFECT_ENHANCED_CHANCE = 0.60f;
    private const float ENEMY_PARALYSIS_EFFECT_CHANCE = 0.90f;

    private bool isEnhancedParalysis = false;
    private bool isEnemyTarget = false;

    public ParalysisEffect(int duration, bool enhanced, bool isEnemy = false)
    {
        isEnhancedParalysis = enhanced;
        isEnemyTarget = isEnemy;
        turnsRemaining = duration;
        isActivatedThisTurn = Random.value <= GetActivationChance();
    }

    private float GetActivationChance()
    {
        if (isEnemyTarget) return ENEMY_PARALYSIS_EFFECT_CHANCE;
        return isEnhancedParalysis ? PARALYSIS_EFFECT_ENHANCED_CHANCE : PARALYSIS_EFFECT_CHANCE;
    }

    public void CheckForActivation()
    {
        if (turnsRemaining > 0)
        {
            isActivatedThisTurn = Random.value <= GetActivationChance();
            turnsRemaining--;
        }
        else
        {
            isActivatedThisTurn = false;
        }
    }

    public bool IsEffectActive()
    {
        return turnsRemaining > 0;
    }
}