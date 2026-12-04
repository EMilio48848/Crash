using UnityEngine;
using UnityEngine.AI;

public class AgentFollow : MonoBehaviour
{
    [SerializeField]
    private Animator characterAnimator;
    private NavMeshAgent navMeshAgent;
    private Transform target;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if(navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = false;
        }
        characterAnimator.Play("Run");
    }

    public void Stop()
    {
        target = null;
        if(navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.ResetPath();
        }
    }

    private void Update()
    {
        if(target != null && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.SetDestination(target.position);
        }
    }
}
