using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "SpawnProjectileLoopAction", menuName = "StateMachine/Acciones/SpawnProjectileLoopAction")]
public class SpawnProjectileLoopAction : SpawnProjectileAction
{
    [Tooltip("Cada cuántos segundos saldrá un nuevo objeto (ej. 0.8 para las Zzz)")]
    public float timeBetweenSpawns = 0.8f;

    private float nextSpawnTime = 0f;

    public override void Execute()
    {
        if (Time.time < nextSpawnTime) return;
        base.Execute();
        nextSpawnTime = Time.time + timeBetweenSpawns;
    }
}