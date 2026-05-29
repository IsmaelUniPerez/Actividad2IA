using System.Collections.Generic;
using UnityEngine;
public class CharacterStats : MonoBehaviour
{
    public float actualStamina = 100f;
    public float maxStamina = 100f;
    public float minStamina = 0f;
    public int atackOpcion = 1;
    public bool isAttacking = false;
    public bool readyToAttack = true;
    public bool underAttack = false;
    [Header("Temporizadores IA")]
    public float ActionCooldown = 0f;
    public Dictionary<string, float> timers = new Dictionary<string, float>();
}