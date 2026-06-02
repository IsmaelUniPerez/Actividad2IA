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
            new Sequence(
                new ConditionPlayerInArea(bossScriptHub),
                new ActionLookAtPlayer(bossScriptHub),

                new Selector(
                    new Sequence(
                        new ConditionCheckStamina(bossScriptHub),
                        new ActionAlertRest(bossScriptHub)
                    ),
                    new DecoratorCheckConfidence(bossScriptHub,
                        new Selector(
                            new Sequence(
                                new ConditionThreatDetected(bossScriptHub, ConditionThreatDetected.ThreatType.Projectile),
                                new ActionDefend(bossScriptHub, "Shield")
                            ),
                            new Sequence(
                                new ConditionThreatDetected(bossScriptHub, ConditionThreatDetected.ThreatType.Melee),
                                new ActionDefend(bossScriptHub, "Parry")
                            ),
                            new ActionAlertRest(bossScriptHub)
                        )
                    ),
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
                )
            ),
            new ActionDeepSleep(bossScriptHub)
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