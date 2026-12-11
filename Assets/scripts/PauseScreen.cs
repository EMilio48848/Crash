using UnityEngine;

public class PauseScreen : MonoBehaviour
{
    [SerializeField]
    private Animator animator;
    [SerializeField]
    private string soundName;
    private bool isActive = false;

    public void Show()
    {
        if(isActive) return;
        isActive = true;
        SoundManager.instance.Play(soundName);
        Pause();
        animator.Play("Show");
    }

    public void Hide()
    {
        if(!isActive) return;
        isActive = false;
        Resume();
        animator.Play("Hide");
    }

    public void Pause()
    {
        Time.timeScale = 0;
    }

    public void Resume()
    {
        Time.timeScale = 1;
    }
}
