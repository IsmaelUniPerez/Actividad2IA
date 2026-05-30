using UnityEngine;

public class BossSenses : MonoBehaviour
{
    public Transform playerTransform;
    public bool isPlayerInArea = false;
    private float lastAttackTime = 0f;

    public bool IsAttackCooldownReady(float cooldownDuration)
    {
        return Time.time >= lastAttackTime + cooldownDuration;
    }

    public void TrackAttackTimestamp()
    {
        lastAttackTime = Time.time;
    }

    public float DistanceToPlayer => playerTransform != null ? Vector3.Distance(transform.position, playerTransform.position) : float.MaxValue;

    public float AngleToPlayer
    {
        get
        {
            if (playerTransform == null) return 180f;

            Vector3 directionToPlayer = (playerTransform.position - transform.position);
            directionToPlayer.y = 0;
            Vector3 flatForward = transform.forward;
            flatForward.y = 0;
            return Vector3.Angle(flatForward, directionToPlayer.normalized);
        }
    }
}