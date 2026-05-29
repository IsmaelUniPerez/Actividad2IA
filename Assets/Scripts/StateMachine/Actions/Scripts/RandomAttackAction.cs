using UnityEngine;
using Actividad2.StateMachine;

[CreateAssetMenu(fileName = "RandomAttackAction", menuName = "StateMachine/Acciones/RandomAttackAction")]
public class RandomAttackAction : StateAction
{
    [Tooltip("El nombre del objetivo que tiene el script CharacterStats (ej. 'Boss')")]
    public string targetName;

    [Tooltip("El número más bajo posible para tu ataque (ej. 0)")]
    public int ataqueMinimo = 0;

    [Tooltip("El número más alto posible para tu ataque (ej. 2, si tienes ataques 0, 1 y 2)")]
    public int ataqueMaximo = 2;

    public override void Execute()
    {
        GameObject target = GameObject.Find(targetName);
        if (target != null)
        {
            CharacterStats stats = target.GetComponent<CharacterStats>();
            if (stats != null)
            {
                stats.atackOpcion = Random.Range(ataqueMinimo, ataqueMaximo + 1);
            }
        }
    }
}