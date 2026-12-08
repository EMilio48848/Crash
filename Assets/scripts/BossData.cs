using UnityEngine;

[CreateAssetMenu(fileName = "BossData", menuName = "Scriptable Objects/BossData")]
public class BossData : ScriptableObject
{
    public GameObject attackParticles;
    public GameObject hitParticles;
    public GameObject deathParticles;
    public GameObject stunParticles;
    public float maxHealth;
    public float attackRange;
    public float damageRange;
    public float moveSpeed;
    public float attackTime;
    public float stunTime;
    public string appearSound;
    public string chaseSound;
    public string attackSound;
    public string damageSound;
    public string deathSound;
    public string stunSound;
    [SerializeField][Range(0f, 1f)]
    private float stunProbability;

    public bool CanBeStunned
    {
        get{return Random.value <= stunProbability; }
    }
}
