using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private string active = "active";
    public string checkpointId;
    public bool activated;
    private Animator anim;
    private void Start() {
        anim = GetComponent<Animator>();
    }

    [ContextMenu("Generate Id")]
    private void GenerateId() {
        checkpointId = System.Guid.NewGuid().ToString();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.GetComponent<Player>() != null && !activated)
        {
            ActivateCheckpoint();
        }
    }

    public void ActivateCheckpoint()
    {
        activated = true; 
        AudioManager.instance.PlaySFX(5, transform);
        if (anim == null) anim = GetComponent<Animator>();
        anim.SetBool(active, true);
    }
}
