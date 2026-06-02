using UnityEngine;

public class BossHitboxActuator : MonoBehaviour
{
    public BossScriptHub bossScriptHub;

    private void Start()
    {
        bossScriptHub = GetComponentInParent<BossScriptHub>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bossScriptHub.stats.hasLandedHit = true;
        }
    }
}