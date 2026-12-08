using System.Collections;
using UnityEngine;
public enum BossState {Idle, Chasing, Attacking, Stun, Damage, Dead}

public class Boss : MonoBehaviour
{
    [SerializeField]
    private BossData bossData;
    [SerializeField]
    private Animator characterAnimator;
    private BossState currentState;
    public BossState CurrentState => currentState;
    private AgentFollow agentFollow;
    private Transform player;
    private PlayerCollision playerCollision;
    private Health health;

    private void Awake()
    {
        agentFollow = GetComponent<AgentFollow>();
        health = GetComponent<Health>();
        health.SetMaxHealth(bossData.maxHealth);
        currentState = BossState.Idle;
    }

    private void Start()
    {
        health.Initialize();
        SoundManager.instance.Play(bossData.appearSound);
    }

    public void SetTarget(Transform target)
    {
        if(player !=null) return;
        player = target;
        agentFollow.SetTarget(target);
        currentState = BossState.Chasing;
        playerCollision = player.GetComponent<PlayerCollision>();
    }

    public void RemoveTarget()
    {
        StopAllCoroutines();
        player = null;
        agentFollow.Stop();
        agentFollow.SetTarget(null);
        currentState = BossState.Idle;
        characterAnimator.CrossFade("Idle", 0.1f);
    }

    private void Update()
    {
        if(currentState == BossState.Chasing)
        {
            CheckPlayerDistance();
        }
        if(currentState == BossState.Chasing)
        {
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
    }

    public bool IsPLayerInRange(float range)
    {
        return Vector3.Distance(transform.position , player.position) <= range;
    }

    private void CheckPlayerDistance()
    {
        if(IsPLayerInRange(bossData.attackRange))
        {
            agentFollow.Stop();
            currentState = BossState.Attacking;
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        characterAnimator.CrossFade("Attack", 0.1f);
        yield return new WaitForSeconds(bossData.attackTime);
        if(IsPLayerInRange(bossData.damageRange))
        {
            PoolManager.Instance.GetObject(bossData.attackParticles, player.position);
            playerCollision.TryHitPlayer();
        }
        yield return characterAnimator.WaitForCurrentAnimation();
        if(bossData.CanBeStunned)
        {
            StartCoroutine(Stun());
        }
        else
        {
            SetChase();
        }
    }

    private IEnumerator Stun()
    {
        currentState = BossState.Stun;
        characterAnimator.CrossFade("Stun", 0.1f);
        yield return new WaitForSeconds(bossData.stunTime);
        SetChase();
    }

    public void OnDamage()
    {
        StopAllCoroutines();
        StartCoroutine(Damage());
    }

    private IEnumerator Damage()
    {
        SoundManager.instance.Play(bossData.damageSound);
        currentState = BossState.Damage;
        characterAnimator.CrossFade("Hit", 0.1f);
        yield return characterAnimator.WaitForCurrentAnimation();
        SetChase();
    }

    private void SetChase()
    {
        currentState = BossState.Chasing;
        agentFollow.SetTarget(player);
    }

    public void Die()
    {
        PoolManager.Instance.GetObject(bossData.deathParticles, transform.position);
        StopAllCoroutines();
        currentState = BossState.Dead;
        characterAnimator.CrossFade("Die", 0.1f);
        SoundManager.instance.Play(bossData.deathSound);
    }
}
