using System.Collections.Generic;
using UnityEngine;

public class BODFightArena : MonoBehaviour
{
    [SerializeField] private List<StateInfo> states;
    [SerializeField] private GameObject bodBoss;

    private int currentStateIndex = 0;
    private float stateTimer;

    private void Start()
    {
        if (states.Count == 0)
        {
            Debug.LogError("No states defined!");
            return;
        }
        currentStateIndex = Random.Range(0, states.Count);
        stateTimer = Mathf.Infinity;

        // Kích hoạt state đầu tiên
        // ActivateState(currentStateIndex);
    }

    private void Update()
    {
        if (states.Count == 0) return;

        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            TransitionToNextState();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            bodBoss.GetComponent<Enemy_BringerOfDeath>().bostFightBegun = true;
            ActivateState(currentStateIndex);
        }
    }

    private void ActivateState(int index)
    {
        for (int i = 0; i < states.Count; i++)
        {
            states[i].stateObject.SetActive(i == index);
        }

        stateTimer = states[index].duration;
        currentStateIndex = index;
    }

    private void TransitionToNextState()
    {
        int nextIndex = (currentStateIndex + 1) % states.Count;
        ActivateState(nextIndex);
    }
}
