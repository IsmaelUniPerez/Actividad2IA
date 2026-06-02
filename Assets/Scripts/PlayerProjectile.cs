using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float speed = 20F;
    public float lifetime = 3f;

    private Vector3 moveDirection;

    public void Launch(Vector3 direction)
    {
        moveDirection = direction.normalized;
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }
        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Boss"))
        {
            Destroy(gameObject);
        }
    }
}
