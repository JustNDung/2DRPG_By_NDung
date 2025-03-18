using UnityEngine;

public class UI_FadeScene : MonoBehaviour
{
    [SerializeField] private string fadeOut = "fadeOut";
    [SerializeField] private string fadeIn = "fadeIn";
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void FadeOut() => animator.SetTrigger(fadeOut);
    public void FadeIn() => animator.SetTrigger(fadeIn);

    // Update is called once per frame
    void Update()
    {
        
    }
}
