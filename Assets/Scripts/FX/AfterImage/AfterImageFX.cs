using UnityEngine;

public class AfterImageFX : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    private float colorLooseRate;
    private GameObjectPooling afterImagePool;

    public void SetUpAfterImage(Sprite sprite, float colorLooseRate, GameObjectPooling afterImagePool)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.color = Color.white; // Reset alpha to 1

        this.colorLooseRate = colorLooseRate;
        this.afterImagePool = afterImagePool;
    }

    private void Update() {
        float alpha = spriteRenderer.color.a - colorLooseRate * Time.deltaTime;
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);

        if (spriteRenderer.color.a <= 0) {
            afterImagePool.Return(gameObject, 0);
        }
    }
}
