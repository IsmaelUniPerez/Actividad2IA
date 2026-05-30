using UnityEngine;

public class BossMovement : MonoBehaviour
{
    public float rotationSpeed = 5.0f;

    public void TurnTowardsTarget(Transform target)
    {
        Vector3 targetDir = target.position - transform.position;
        targetDir.y = 0;

        if (targetDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
