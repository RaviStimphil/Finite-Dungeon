using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitSkillList : MonoBehaviour
{
    public List<GameObject> skills = new List<GameObject>();

    public void AddSkill(GameObject skill)
    {
        skills.Add(skill);
    }

    // Method to remove a skill from this ally unit
    public void RemoveSkill(GameObject skill)
    {
        skills.Remove(skill);
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
