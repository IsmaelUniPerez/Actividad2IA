using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameObject thrustVisualHitbox;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Estadísticas")]
    public float velocidad = 6f;

    [Header("Cooldowns (Segundos)")]
    public float thrustCooldown = 0.5f; 
    public float rangedCooldown = 0.8f; 
    private float nextThrustTime = 0f;
    private float nextRangedTime = 0f;

    private void Start()
    {
        if (thrustVisualHitbox != null)
        {
            thrustVisualHitbox.SetActive(false);
        }
    }

    private void Update()
    {
        HandleRotation();
        if (Mouse.current.leftButton.isPressed && Time.time >= nextThrustTime)
        {
            ExecuteThrustAttack();
            nextThrustTime = Time.time + thrustCooldown;
        }
        if (Mouse.current.rightButton.isPressed && Time.time >= nextRangedTime)
        {
            ExecuteRangedAttack();
            nextRangedTime = Time.time + rangedCooldown;
        }

        if (Keyboard.current == null) return;

        float x = 0f;
        float z = 0f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z -= 1f;

        Vector3 direccion = new Vector3(x, 0f, z).normalized;
        transform.Translate(direccion * velocidad * Time.deltaTime, Space.World);
    }

    private void HandleRotation()
    {
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, transform.position.y, 0));
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mouseScreenPosition);

        if (groundPlane.Raycast(ray, out float rayDistance))
        {
            Vector3 targetPoint = ray.GetPoint(rayDistance);
            Vector3 lookDir = targetPoint - transform.position;
            lookDir.y = 0;

            if (lookDir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDir);
            }
        }
    }

    private void ExecuteThrustAttack()
    {
        if (thrustVisualHitbox != null)
        {
            thrustVisualHitbox.SetActive(true);
            Invoke(nameof(ResetMeleeVisual), 0.3f);
        }
    }

    private void ResetMeleeVisual()
    {
        if (thrustVisualHitbox) thrustVisualHitbox.SetActive(false);
    }

    private void ExecuteRangedAttack()
    {
        if (projectilePrefab != null && firePoint != null)
        {
            GameObject projectileInstance = Instantiate(projectilePrefab, firePoint.position, transform.rotation);
            BossProjectile bulletScript = projectileInstance.GetComponent<BossProjectile>();

            if (bulletScript != null)
            {
                bulletScript.Launch(transform.forward);
            }
        }
    }
}