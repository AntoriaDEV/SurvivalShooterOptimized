using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Data")]
public class EnemyData : ScriptableObject
{
    [SerializeField] int startingHealth = 100;
    [SerializeField] int attackDamage = 10;
    [SerializeField] float timeBetweenAttacks = 0.5f;
    [SerializeField] float sinkSpeed = 2.5f;
    [SerializeField] int scoreValue = 10;
    [SerializeField] AudioClip deathClip;

    public int StartingHealth => startingHealth;
    public int AttackDamage => attackDamage;
    public float TimeBetweenAttacks => timeBetweenAttacks;
    public float SinkSpeed => sinkSpeed;
    public int ScoreValue => scoreValue;
    public AudioClip DeathClip => deathClip;

}
