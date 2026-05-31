using UnityEngine;

public class BossStats : MonoBehaviour
{
    public float actualStamina = 100F;
    public float maxStamina = 100F;
    public float minStamina = 0F;
    public float staminaRecoveryPerSecond = 15F;
    public float meleeRange;
    public float projectileRange;
    public float frontalAngleThreshold = 25F;
    public float attackCooldown = 1.5F;

    public bool isAttacking = false;
    public bool readyToAttack = false;
    public bool underAttack = false;
    public bool isExhaustedSleeping = false;

    private void Start()
    {
        actualStamina = maxStamina;
    }
}