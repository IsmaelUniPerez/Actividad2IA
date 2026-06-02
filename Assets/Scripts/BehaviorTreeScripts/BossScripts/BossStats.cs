using UnityEngine;

public class BossStats : MonoBehaviour
{
    public float actualStamina = 100F;
    public float maxStamina = 100F;
    public float minStamina = 0F;
    public float actualConfidence = 100f;
    public float maxConfidence = 100f;
    public float minConfidence = 0f;
    public float staminaRecoveryPerSecond = 15F;
    public float confidenceRecoveryPerSecond = 15F;
    public float meleeRange;
    public float projectileRange;
    public float frontalAngleThreshold = 25F;
    public float attackCooldown = 1F;
    public float shieldDropTimestamp = 0f;

    public bool isAttacking = false;
    public bool readyToAttack = true;
    public bool underAttack = false;
    public bool isExhaustedSleeping = false; 
     public bool incomingProjectileDetected = false;
    public bool incomingMeleeDetected = false;
    public bool hasLandedHit = false;


    public bool IsFeelingDefensive => (actualConfidence < 50f) || (Time.time < shieldDropTimestamp);

    private void Start()
    {
        actualStamina = maxStamina;
        actualConfidence = maxConfidence;
    }
}