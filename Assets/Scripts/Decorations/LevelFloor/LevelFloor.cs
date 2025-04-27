using TMPro;
using UnityEngine;
using System.Collections;

public class LevelFloor : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer sr;
    [SerializeField] private TextMeshPro tipText;
    private Coroutine blinkCoroutine;
    private bool isPlayingForward = false;
    private bool isAnimating = false; // Thêm biến để kiểm tra animation đang chạy

    [SerializeField] private Sprite initialSR;
    [SerializeField] private Sprite finalSR;
    [SerializeField] private string animBoolParam = "isOpen"; // Thay đổi thành tham số bool

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();

        anim.enabled = false;
        sr.sprite = initialSR;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player")) {
            if (blinkCoroutine == null)
                blinkCoroutine = StartCoroutine(BlinkText());
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player") && Input.GetKeyDown(KeyCode.E) && !isAnimating) {
            anim.enabled = true;
            isPlayingForward = !isPlayingForward;
            anim.SetBool(animBoolParam, isPlayingForward);
            
            // Bắt đầu coroutine để kiểm tra khi animation kết thúc
            StartCoroutine(WaitForAnimationToComplete());
        }
    }
    
    private IEnumerator WaitForAnimationToComplete()
    {
        isAnimating = true;
        
        // Đợi cho animation hoàn thành (điều chỉnh thời gian phù hợp với animation của bạn)
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        
        // Cập nhật sprite sau khi animation hoàn thành
        sr.sprite = isPlayingForward ? finalSR : initialSR;
        
        isAnimating = false;
        anim.enabled = false;
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player")) {
            if (blinkCoroutine != null) {
                StopCoroutine(blinkCoroutine);
                blinkCoroutine = null;

                tipText.enabled = false; 
                anim.enabled = false;
            }
        }
    }

    private IEnumerator BlinkText()
    {
        while (true)
        {
            tipText.enabled = !tipText.enabled;
            yield return new WaitForSeconds(0.5f);
        }
    }
}
