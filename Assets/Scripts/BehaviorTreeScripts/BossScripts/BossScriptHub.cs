using UnityEngine;
[RequireComponent(typeof(BossStats))]
[RequireComponent(typeof(BossSenses))]
[RequireComponent(typeof(BossMovement))]
[RequireComponent(typeof(BossCombat))]

public class BossScriptHub : MonoBehaviour
{
     public BossStats stats;
     public BossSenses senses;
     public BossMovement movement;
    public BossCombat combat;

    private void Awake()
     {
        stats = GetComponent<BossStats>();
        senses = GetComponent<BossSenses>();
        movement = GetComponent<BossMovement>();
        combat = GetComponent<BossCombat>();
    }
}