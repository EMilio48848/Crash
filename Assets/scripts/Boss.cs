using System;
using System.Collections;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [SerializeField]
    private BossData bossData;
    [SerializeField]
    private Animator characterAnimator;
    public enum BossState{Idle, Chasing, Attacking, Stun, Damage, Dead}
    private BossState currentState;
    public BossState CurrentState => currentState;
    private AgentFollow agentFollow;
    private Transform player;
    private PlayerCollision playerCollision;

    private void Awake()
    {
        agentFollow = GetComponent<AgentFollow>();
        currentState = BossState.Idle;
        SoundManager.instance.Play(bossData.appearSound);
    }

    public void SetTarget(Transform target)
    {
        player = target;
        agentFollow.SetTarget(target);
        currentState = BossState.Chasing;
        playerCollision = player.GetComponent<PlayerCollision>();
    }

    private void Update()
    {
        if(currentState == BossState.Chasing)
        {
            CheckPlayerDistance();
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
        characterAnimator.CrossFade("Atack", 0.1f);
        yield return new WaitForSeconds(bossData.attackTime);
        if(IsPLayerInRange(bossData.damageRange))
        {
            playerCollision.TryHitPlayer();
        }
        yield return characterAnimator.WaitForCurrentAnimation();
        StartCoroutine(Stun());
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
