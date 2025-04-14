using UnityEngine;

public class AfterImageFX : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    private float colorLooseRate;

    public void SetUpAfterImage(Sprite sprite, float colorLooseRate)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.color = Color.white; // Reset alpha to 1

        this.colorLooseRate = colorLooseRate;
    }

    private void Update() {
        float alpha = spriteRenderer.color.a - colorLooseRate * Time.deltaTime;
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);

        if (spriteRenderer.color.a <= 0) {
            PoolManager.Instance.Return("PlayerAfterImagePool", gameObject, 0);
        }
    }
}
