using UnityEngine;
using AI26.BehaviorTree;

public class BossDecisionEngine : MonoBehaviour
{
    private BossScriptHub bossScriptHub;
    private Task treeRoot;

    private void Start()
    {
        bossScriptHub = GetComponent<BossScriptHub>();

        treeRoot = new Selector(
                new Sequence(new ConditionCheckStamina(bossScriptHub),
                new ActionRegenerateStamina(bossScriptHub)
                ),
                new Sequence(
                    new ConditionPlayerInArea(bossScriptHub),
                    new ActionLookAtPlayer(bossScriptHub),
                    new Selector(
                        new Sequence(
                            new ConditionCheckDistance(bossScriptHub, ConditionCheckDistance.DistanceMode.CloserThanMelee),
                            new ConditionCheckAngle(bossScriptHub, false),
                            new ActionPlayAttack(bossScriptHub, "Sweeping")
                        ),
                        new Sequence(
                            new ConditionCheckDistance(bossScriptHub, ConditionCheckDistance.DistanceMode.CloserThanMelee),
                            new ConditionCheckAngle(bossScriptHub, true),
                            new ActionPlayAttack(bossScriptHub, "Thrusting")
                        ),
                        new Sequence(
                            new ConditionCheckDistance(bossScriptHub, ConditionCheckDistance.DistanceMode.FurtherThanMelee),
                            new ActionPlayAttack(bossScriptHub, "Ranged")
                        )
                    )
                ),
                new ActionPlayAttack(bossScriptHub, "Sleeping/Inactive")
            );
    }

    private void FixedUpdate()
    {
        if (treeRoot != null)
        {
            treeRoot.Run();
        }
    }
}