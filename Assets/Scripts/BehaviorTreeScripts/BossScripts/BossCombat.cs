using UnityEngine;

public class BossCombat : MonoBehaviour
{
    private BossScriptHub bossScriptHub;

    public GameObject sweepingAttack;
    public GameObject thrustingAttack;
    public GameObject spear;
    public Transform firePoint;

    public GameObject shieldVisual;
    public GameObject parryVisual;

    [HideInInspector]
    public string currentDefenseMode = "None";

    private void Start()
    {
        bossScriptHub = GetComponent<BossScriptHub>();
        ResetVisualHitboxes();
        ResetDefenseVisuals();
    }

    public void ApplyTickRecovery(float staminaAmount, float confidenceAmount)
    {
        bossScriptHub.stats.actualStamina += staminaAmount * Time.deltaTime;
        bossScriptHub.stats.actualConfidence += confidenceAmount * Time.deltaTime;

        bossScriptHub.stats.actualStamina = Mathf.Min(bossScriptHub.stats.actualStamina, bossScriptHub.stats.maxStamina);
        bossScriptHub.stats.actualConfidence = Mathf.Min(bossScriptHub.stats.actualConfidence, bossScriptHub.stats.maxConfidence);
    }

    public void ExecuteDefense(string defenseType)
    {
        if (currentDefenseMode == defenseType) return;
        ResetDefenseVisuals();
        currentDefenseMode = defenseType;

        if (defenseType == "Shield") shieldVisual.SetActive(true);
        if (defenseType == "Parry") parryVisual.SetActive(true);
        bossScriptHub.stats.isAttacking = false;
        bossScriptHub.stats.readyToAttack = false;
        bossScriptHub.stats.shieldDropTimestamp = Time.time + 2.5f;
    }

    public void ExecuteAttack(string attackType)
    {
        bossScriptHub.stats.isAttacking = true;
        bossScriptHub.stats.readyToAttack = false;
        ResetVisualHitboxes();
        bossScriptHub.stats.hasLandedHit = false;

        switch (attackType)
        {
            case "Sweeping":
                HandleStamina(-15f);
                if (sweepingAttack) sweepingAttack.SetActive(true);
                Invoke(nameof(FinishMeleeAttack), 0.5f);
                break;
            case "Thrusting":
                HandleStamina(-12f);
                if (thrustingAttack) thrustingAttack.SetActive(true);
                Invoke(nameof(FinishMeleeAttack), 0.5f);
                break;
            case "Ranged":
                HandleStamina(-7f);
                Vector3 spawnPos = firePoint.position;
                Vector3 targetDir = (bossScriptHub.senses.playerTransform.position - spawnPos);
                targetDir.y = 0;
                GameObject projectileInstance = Instantiate(spear, spawnPos, Quaternion.identity);
                BossProjectile bossProjectile = projectileInstance.GetComponent<BossProjectile>();
                bossProjectile.Launch(targetDir, bossScriptHub);
                Invoke(nameof(FinishRangeAttack), 0.5f);
                break;
        }
    }
    public void AttackMissed(bool missedAttack)
    {
        if(missedAttack)
        {
            HandleConfidence(-15);
        }
        else
        {
            if(bossScriptHub.stats.actualConfidence < bossScriptHub.stats.maxConfidence)
            {
                HandleConfidence(5);
            }
        }

    }
    public void FinishMeleeAttack()
    {
        ResetVisualHitboxes();
        bossScriptHub.stats.isAttacking = false;
        if (currentDefenseMode == "None" && !bossScriptHub.stats.hasLandedHit && !bossScriptHub.stats.underAttack)
        {
            AttackMissed(true);
        }
        else
        { 
            AttackMissed(false);
        } 

        Invoke(nameof(ResetAttackCooldown), bossScriptHub.stats.attackCooldown);
    }

    public void FinishRangeAttack()
    {
        bossScriptHub.stats.isAttacking = false;
        Invoke(nameof(ResetAttackCooldown), bossScriptHub.stats.attackCooldown);
    }
    public void StopDefense()
    {
        if (currentDefenseMode == "None")
        {
            return;
        }

        ResetDefenseVisuals();
        currentDefenseMode = "None";
        bossScriptHub.stats.isAttacking = false;
        bossScriptHub.stats.readyToAttack = true;
    }

    private void ResetAttackCooldown()
    {
        bossScriptHub.stats.readyToAttack = true;
    } 
    private void ResetVisualHitboxes()
    {
        if (sweepingAttack) sweepingAttack.SetActive(false);
        if (thrustingAttack) thrustingAttack.SetActive(false);
    }
    private void ResetDefenseVisuals()
    {
        if (shieldVisual) shieldVisual.SetActive(false);
        if (parryVisual) parryVisual.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerMelee"))
        {
            if (bossScriptHub.stats.incomingMeleeDetected) return;
            UnderMeeleAttack();

            if (currentDefenseMode == "Parry" || bossScriptHub.stats.actualConfidence <= 50f)
            {
                HandleConfidence(15F);
                HandleStamina(-5f);
                bossScriptHub.stats.shieldDropTimestamp = Time.time + 2.5f;
            }
            else
            {
                HandleConfidence(-10F);
                HandleStamina(-10f);
            }
        }

        if (other.CompareTag("PlayerProjectile"))
        {
            UnderRangeAttack();
            if (currentDefenseMode == "Shield")
            {
                HandleConfidence(15F);
                HandleStamina(-5f);
                bossScriptHub.stats.shieldDropTimestamp = Time.time + 2.5f;
            }
            else
            {
                HandleConfidence(-10F);
                HandleStamina(-10f);
            }
            Destroy(other.gameObject);
        }
    }
    private void UnderMeeleAttack()
    {
        bossScriptHub.stats.underAttack = true;
        bossScriptHub.stats.incomingMeleeDetected = true;
        CancelInvoke(nameof(ClearMeleeThreat));

        Invoke(nameof(ClearMeleeThreat), 0.8f);
    }

    private void UnderRangeAttack()
    {
        bossScriptHub.stats.underAttack = true;
        bossScriptHub.stats.incomingProjectileDetected = true;
        CancelInvoke(nameof(ClearProjectileThreat));

        Invoke(nameof(ClearProjectileThreat), 0.8f);
    }
    private void ClearMeleeThreat()
    {
        bossScriptHub.stats.underAttack = false;
        bossScriptHub.stats.incomingMeleeDetected = false;
    }

    private void ClearProjectileThreat()
    {
        bossScriptHub.stats.underAttack = false;
        bossScriptHub.stats.incomingProjectileDetected = false;
    }

    private void HandleStamina(float cost)
    {
        bossScriptHub.stats.actualStamina += cost;
        bossScriptHub.stats.actualStamina = Mathf.Max(bossScriptHub.stats.actualStamina, 0f);
    }

    private void HandleConfidence(float cost)
    {
        bossScriptHub.stats.actualConfidence += cost;
        bossScriptHub.stats.actualConfidence = Mathf.Clamp(bossScriptHub.stats.actualConfidence, bossScriptHub.stats.minConfidence, bossScriptHub.stats.maxConfidence);
    }
}