using UnityEngine;

public class BossCombat : MonoBehaviour
{
    private BossScriptHub bossScriptHub;

    public GameObject sweepingAttack;  
    public GameObject thrustingAttack;
    public GameObject spear;
    public Transform firePoint;

    private void Start()
    {
        bossScriptHub = GetComponent<BossScriptHub>();

        ResetVisualHitboxes();
    }

    public void ExecuteAttack(string attackType)
    {
        bossScriptHub.stats.isAttacking = true;
        bossScriptHub.stats.readyToAttack = false;

        ResetVisualHitboxes();

        switch (attackType)
        {
            case "Sweeping":
                bossScriptHub.stats.actualStamina -= 20f;
                if (sweepingAttack) sweepingAttack.SetActive(true);
                break;

            case "Thrusting":
                bossScriptHub.stats.actualStamina -= 25f;
                if (thrustingAttack) thrustingAttack.SetActive(true);
                break;

            case "Ranged":
                bossScriptHub.stats.actualStamina -= 15f;
                Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
                Vector3 targetDir = (bossScriptHub.senses.playerTransform.position - spawnPos);
                targetDir.y = 0;
                GameObject projectileInstance = Instantiate(spear, spawnPos, Quaternion.identity);
                BossProjectile projectileScript = projectileInstance.GetComponent<BossProjectile>();
                projectileScript.Launch(targetDir);
                break;
        }

        Invoke(nameof(FinishAttack), 0.5f);
    }

    private void FinishAttack()
    {
        ResetVisualHitboxes();
        bossScriptHub.stats.isAttacking = false;
        Invoke(nameof(ResetAttackCooldown), bossScriptHub.stats.attackCooldown);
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerMelee"))
        {
            TakeDamageOrDrainStamina(20f);
        }

        if (other.CompareTag("PlayerProjectile"))
        {
            TakeDamageOrDrainStamina(15f);
            Destroy(other.gameObject);
        }
    }

    private void TakeDamageOrDrainStamina(float cost)
    {
        bossScriptHub.stats.actualStamina -= cost;
        bossScriptHub.stats.actualStamina = Mathf.Max(bossScriptHub.stats.actualStamina, 0f);
    }
}