using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "Action_SpawnProjectile", menuName = "StateMachine/Acciones/Spawn Projectile")]
public class SpawnProjectileAction : SpawnAction
{
    [Tooltip("Velocidad a la que viajará el proyectil hacia el frente")]
    public float speed = 15f;

    [Tooltip("Tiempo en segundos que tardará en destruirse automáticamente")]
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
                rb.linearVelocity = clon.transform.forward * speed;
            }
            else
            {
                Movement motor = clon.GetComponent<Movement>();
                if (motor == null)
                {
                    motor = clon.AddComponent<Movement>();
                }
                motor.direction = clon.transform.forward;
                motor.speed = speed;
            }
        }
    }
}