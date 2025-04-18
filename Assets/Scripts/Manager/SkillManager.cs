using System;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public static SkillManager instance;
    private Dictionary<string, MultiPhaseSkillHandler> multiPhaseSkillHandler = new Dictionary<string, MultiPhaseSkillHandler>();
    public List<MultiPhaseSkillSO> multiPhaseSkills = new List<MultiPhaseSkillSO>();
    public Dash_Skill dash {get; private set;}
    public Clone_Skill clone {get; private set;}
    public Sword_Skill sword { get; private set; }
    public BlackHole_Skill blackHole { get; private set; }
    public Crystal_Skill crystal { get; private set; }
    public Parry_Skill parry { get; private set; }
    public Dodge_Skill dodge { get; private set; }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeSkillHandler();

        dash = GetComponent<Dash_Skill>();
        clone = GetComponent<Clone_Skill>();
        sword = GetComponent<Sword_Skill>();
        blackHole = GetComponent<BlackHole_Skill>();
        crystal = GetComponent<Crystal_Skill>();
        parry = GetComponent<Parry_Skill>();
        dodge = GetComponent<Dodge_Skill>();
    }

    private void InitializeSkillHandler()
    {
        for (int i = 0; i < multiPhaseSkills.Count; i++)
        {
            multiPhaseSkillHandler[multiPhaseSkills[i].name] = new MultiPhaseSkillHandler(gameObject, multiPhaseSkills[i]);
        }
    }

    private void Update()
    {
        foreach (var handler in multiPhaseSkillHandler.Values)
        {
            handler.Update();
        }
    }

    public void ActivateSkill(string skillName)
    {
        if (multiPhaseSkillHandler.ContainsKey(skillName))
        {
            multiPhaseSkillHandler[skillName].TryActivate();
        }
        else
        {
            Debug.LogWarning($"Skill {skillName} not found in SkillManager.");
        }

    }

    public bool IsSkillOnCooldown(string skillName)
    {
        if (multiPhaseSkillHandler.ContainsKey(skillName))
        {
            return multiPhaseSkillHandler[skillName].IsOnCooldown();
        }
        else
        {
            Debug.LogWarning($"Skill {skillName} not found in SkillManager.");
            return false;
        }
    }

    
}
