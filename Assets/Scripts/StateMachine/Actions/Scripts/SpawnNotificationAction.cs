using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "SpawnProjectileAction", menuName = "StateMachine/Acciones/SpawnProjectileAction")]
public class SpawnNotificationAction : SpawnAction
{
    [Tooltip("Dirección hacia la que se moverá (Ej. X=1, Y=1 es diagonal hacia arriba a la derecha)")]
    public Vector3 movementDirection = new Vector3(1f, 1f, 0f);

    [Tooltip("Velocidad a la que viajará el objeto")]
    public float speed = 10f;

    [Tooltip("Tiempo en segundos que tardará en desaparecer de la escena")]
    public float lifeTime = 3f;

    public override void Execute()
    {
        GameObject clon = Spawn();

        if (clon != null)
        {
            Destroy(clon, lifeTime);
            Rigidbody rb = clon.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = movementDirection.normalized * speed;
            }
            else
            {
                Movement motor = clon.AddComponent<Movement>();
                motor.direction = movementDirection.normalized;
                motor.speed = speed;
            }
        }
    }
}
public class Movement : MonoBehaviour
{
    public Vector3 direction;
    public float speed;

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }
}