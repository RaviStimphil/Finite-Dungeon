using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillDisplay : MonoBehaviour
{
    public TMP_Text nameSkill;
    public TMP_Text description;
    public TMP_Text initialDamage;

    public int sourceDamage;
    public GameObject skillObject;
    public SkillData entity;
    // Start is called before the first frame update
    void Start()
    {   
        


    }

    // Update is called once per frame
    void Update()
    {
        if(skillObject != null){
            entity = skillObject.gameObject.GetComponent<SkillData>();

            nameSkill.text = entity.skillName;
            description.text = entity.skillDescription;
        }
        
    }
}
