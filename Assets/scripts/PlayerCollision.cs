using System.Net;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class PlayerCollision : MonoBehaviour
{
      [SerializeField]
      private UnityEvent<int> onCoinsCollected;
      [SerializeField]
      private UnityEvent onContinueCollected;
      [SerializeField]
      private UnityEvent onLevelGameCollected;
      [SerializeField]
      private UnityEvent onMaskCollected;
    [SerializeField]
    private UnityEvent<Transform> onEnemyHit;
    [SerializeField]
    private UnityEvent onPlayerLose;
    [SerializeField]
    private UnityEvent onFall;
    [SerializeField]
    private UnityEvent<Transform> onCheckpointCollected;
    [SerializeField]
    private UnityEvent onSpecialJump;
    [SerializeField]
    private RollController rollController;
    private Invincibility invincibility;
    private JumpController jumpController;
    private void Awake()
    {
        invincibility = GetComponent<Invincibility>();
        jumpController = GetComponent<JumpController>();
    }
    private void OnTriggerEnter(Collider other)
      {
            if(other.CompareTag("Coin"))
            {
                  if(other.TryGetComponent(out Coin coin))
                  {
                        onCoinsCollected?.Invoke(coin.CoinValue);
                        coin.onGrabbed();
                  }
            }
            else if(other.CompareTag("Enemy"))
            {
                  if(invincibility.IsGhost)return;
                  if(other.TryGetComponent(out Enemy enemy))
                  {
                        if(rollController.IsRolling || invincibility.IsInvincible)
                        {
                        enemy.Die();
                        onEnemyHit?.Invoke(enemy.transform);
                        }
                        else
                        {
                        PoolManager.Instance.GetObject(enemy.HitParticles, transform.position);
                        onPlayerLose?.Invoke();
                        }
                  }
            }
            else if(other.CompareTag("Bullet"))
            {
                  TryHitPlayer();
            }
            else if(other.CompareTag("Box"))
            {
                  if(other.TryGetComponent(out Box box))
                  {
                        if(rollController.IsRolling || invincibility.IsInvincible)
                        {
                              box.Break();
                        }
                  }
            }
            else if(other.CompareTag("Boss"))
            {
                  if(other.TryGetComponent(out Boss boss))
                  {
                        if(rollController.IsRolling && boss.CurrentState == BossState.Stun)
                        {
                              other.GetComponent<Health>()?.TakeDamege(1);
                        }
                  }
            }
            else if(other.CompareTag("Checkpoint"))
            {
                  if(other.TryGetComponent(out Item item))
                  {
                        onCheckpointCollected?.Invoke(item.transform);
                        item.Collect();
                  }
            }
            else if(other.CompareTag("Cliff"))
            {
                  jumpController.HasGravity = false;
                  onFall?.Invoke();
            }
            else if (other.CompareTag("Mask"))
            {
                  if(other.TryGetComponent(out Item item))
                  {
                        onMaskCollected?.Invoke();
                        item.Collect();
                  }
            }
            else if(other.CompareTag("Continue"))
            {
                  if(other.TryGetComponent(out Item item))
                  {
                        onContinueCollected?.Invoke();
                        item.Collect();
                  }
            }
            else if(other.CompareTag("LevelGem"))
            {
                  if(other.TryGetComponent(out Item item))
                  {
                        onLevelGameCollected?.Invoke();
                        item.Collect();
                  }
            }
      }

      public void TryHitPlayer()
      {
            if(invincibility.IsGhost) return;
            onPlayerLose?.Invoke();
      }
      private void OnControllerColliderHit(ControllerColliderHit hit)
      {
            Collider collider = hit.collider;
            if(collider.CompareTag("Box"))
            {
                  if(collider.TryGetComponent(out Box box))
                  {
                        if(IsCharacterOnTop(hit))
                        {
                              box.Break();
                              jumpController.Jump();
                        }
                        else if(invincibility.IsInvincible)
                        {
                              box.Break();
                        }
                  }
            }
            else if(collider.CompareTag("Boss"))
            {
                  if(collider.TryGetComponent(out Boss boss))
                  {
                        if(boss.CurrentState != BossState.Dead && boss.CurrentState != BossState.Damage)
                        {
                              TryHitPlayer();
                        }
                  }
            }
            else if(collider.CompareTag("Trampoline"))
            {
                  if(IsCharacterOnTop(hit))
                  {
                        onSpecialJump?.Invoke();
                        if(collider.TryGetComponent(out Animator animator))
                        {
                              animator.Play("Jump", 0, 0f);
                        }
                  }
            }
      }
      private bool IsCharacterOnTop(ControllerColliderHit hit) 
      {
            return hit.normal.y > 0.5f;
      }
}

[System.Serializable]
public class ItemData
{
      public string itemTag;
      public UnityEvent itemEvent;
}