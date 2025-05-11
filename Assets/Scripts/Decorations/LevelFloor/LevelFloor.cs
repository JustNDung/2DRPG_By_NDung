using TMPro;
using UnityEngine;
using System.Collections;

public class LevelFloor : MonoBehaviour
{
    [Header("Prompt Text")]
    [SerializeField] private TextMeshPro promptText;
    private Color blinkColor;
    private Color defaultColor;

    [Space]
    private Player player;
    [SerializeField] private float detectionRange = 3f;
    
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite alternateSprite;
    
    private bool isPlayerNear = false;
    private bool isAnimationInProgress = false;
    private bool isEnabled = false;
    
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        player = PlayerManager.instance.player;
        
        SetupPromptText();
            
        // Đảm bảo animator bị vô hiệu hóa khi bắt đầu
        animator.enabled = false;
        
        // Thiết lập sprite mặc định    
        spriteRenderer.sprite = defaultSprite;
    }

    void SetupPromptText() {
        defaultColor = promptText.color;
        blinkColor = promptText.color;
        promptText.enabled = false;
    }
    
    void Update()
    {
        // Kiểm tra nếu người chơi ở gần
        if (player != null && Vector3.Distance(player.transform.position, transform.position) <= detectionRange)
        {
            promptText.enabled = true;
            BlinkText();
            if (!isPlayerNear)
            {
                isPlayerNear = true;
            }
            
            // Kiểm tra nếu người chơi nhấn phím E và không có animation đang chạy
            if (Input.GetKeyDown(KeyCode.E) && !isAnimationInProgress)
            {
                ToggleFloorState();
            }
        }
        else
        {
            promptText.enabled = false;
            if (isPlayerNear)
            {
                isPlayerNear = false;
            }
        }
    }

    private void BlinkText()
    {
        // Sử dụng Mathf.PingPong để thay đổi alpha qua lại
        blinkColor.a = Mathf.Round(Mathf.PingPong(Time.unscaledTime * 2.0f, 1));
    
        // Gán alpha mới cho text
        promptText.color = blinkColor;
    }
    
    void ToggleFloorState()
    {
        isAnimationInProgress = true;
        
        // Bật animator
        animator.enabled = true;
        
        // Chạy animation tương ứng dựa trên trạng thái hiện tại
        if (!isEnabled)
        {
            animator.SetTrigger("enable");
            StartCoroutine(WaitForAnimationToComplete());
        }
        else
        {
            animator.SetTrigger("disable");
            StartCoroutine(WaitForAnimationToComplete());
        }
    }
    
    IEnumerator WaitForAnimationToComplete()
    {
        // Đợi cho animation hoàn thành
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        float animationLength = stateInfo.length;
        
        yield return new WaitForSeconds(animationLength);
        
        // Sau khi animation hoàn thành, cập nhật trạng thái và sprite
        isEnabled = !isEnabled;
        spriteRenderer.sprite = isEnabled ? alternateSprite : defaultSprite;
        
        // Tắt animator sau khi animation hoàn thành
        animator.enabled = false;
        isAnimationInProgress = false;
    }
    
    
    void OnDrawGizmosSelected()
    {
        // Hiển thị phạm vi phát hiện trong Scene view
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
