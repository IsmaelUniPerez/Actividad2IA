using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float speed = 20F;
    public float lifetime = 3f;
    [HideInInspector] public BossScriptHub bossScriptHub;
    private float age = 0f;

    private Vector3 moveDirection;

    public void Launch(Vector3 direction, BossScriptHub _bossScriptHub)
    {
        bossScriptHub = _bossScriptHub;
        moveDirection = direction.normalized;
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }
    }

    private void FixedUpdate()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
        age += Time.deltaTime;
        if (age >= lifetime)
        {
            EvaluateProjectileResult(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == bossScriptHub.gameObject)
        {
            return;
        }


        if (other.CompareTag("Player"))
        {
            EvaluateProjectileResult(true);
        }
    }

    private void EvaluateProjectileResult(bool hitPlayer)
    {
            if (hitPlayer)
            {
                bossScriptHub.stats.hasLandedHit = true;
                bossScriptHub.combat.AttackMissed(false);
            }
            else
            {
                bossScriptHub.stats.hasLandedHit = false;
                bossScriptHub.combat.AttackMissed(true);
            }
        Destroy(gameObject);
    }
}