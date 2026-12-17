using TMPro;
using UnityEngine;

public class PopUpTextFX : MonoBehaviour
{
    private TextMeshPro myText;
    [SerializeField] private float speed;
    [SerializeField] private float disappearSpeed;
    [SerializeField] private float colorLooseSpeed;
    [SerializeField] private float lifeTime = 2f;
    private float textTimer, riseSpeed;

    void Awake()
    {
        myText = GetComponent<TextMeshPro>();
    }

    void OnEnable()
    {
        // Ensure we have the TextMeshPro component when object is reactivated from pool
        if (myText == null)
        {
            myText = GetComponent<TextMeshPro>();
        }
    }

    public void SetupText(string text, Vector3 textPosition)
    {
        if (myText == null)
        {
            myText = GetComponent<TextMeshPro>();
        }

        myText.text = text;
        myText.color = new Color(myText.color.r, myText.color.g, myText.color.b, 1f);
        transform.position = textPosition;
        textTimer = lifeTime;
        riseSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, transform.position.y + 1), riseSpeed * Time.deltaTime);
        textTimer -= Time.deltaTime;

        if (textTimer < 0)
        {
            float alpha = myText.color.a - colorLooseSpeed * Time.deltaTime;
            myText.color = new Color(myText.color.r, myText.color.g, myText.color.b, alpha);

            if (myText.color.a < .5f) {
                riseSpeed = disappearSpeed;
            }

            if (myText.color.a <= 0) {
                // Return to pool when the text is completely transparent
                PoolManager.Instance.Return("PopUpTextPool", gameObject, 0);
            }
        }
    }
}
