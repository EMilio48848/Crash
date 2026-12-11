using UnityEngine;
using UnityEngine.Events;

public class JumpController : MonoBehaviour
{
    [SerializeField]
    private CharacterController characterController;
    [SerializeField]
    private UnityEvent onJump;
    [SerializeField]
    private float jumpVelocity = 8f;
    [SerializeField]
    private float gravity = -15f;
    private float verticalVelocity;
    public float VerticalVelocity => verticalVelocity;
    private bool hasGravity = true;

    public bool HasGravity
    {
        set
        {
            hasGravity = value;
            if(!hasGravity)
            {
                verticalVelocity = 0f;
            }
        }
    }

    private void Update()
    {
        if(characterController.isGrounded)
        {
            if(verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
        }
        else
        {
            if(hasGravity)
            {
                verticalVelocity += gravity * Time.deltaTime;
            }
        }
    }

    public void TryJump()
    {
        if(characterController.isGrounded)
        {
            Jump();
        }
    }
    public void Jump()
    {
        onJump?.Invoke();
        verticalVelocity = jumpVelocity;
    }

    public void SpecialJump(float SpecialJump)
    {
        onJump?.Invoke();
        verticalVelocity = SpecialJump;
    }
}
