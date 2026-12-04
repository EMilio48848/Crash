using System.Collections;
using UnityEngine;

public static class AnimatorExtensions
{
    public static IEnumerator WaitForCurrentAnimation(this Animator animator, int layer = 0)
    {
        yield return null;
        while (animator.IsInTransition(layer))
            yield return null;
        int stateHash = animator.GetCurrentAnimatorStateInfo(layer).fullPathHash;
        while (true)
        {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(layer);
            if(info.fullPathHash != stateHash) yield break;
            if(info.normalizedTime >= 1f) yield break;
            yield return null;
        }
    }
}
