using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillButtonBattle : MonoBehaviour
{
    public GameObject originSkill;
    public StateTurnMachine stateMachine;
    public GameObject originSource;
    public Sprite skillIcon;
    public TMP_Text skillName;
    public TMP_Text skillDescription;
    private SkillData skilly;
    private UnitStats originStats;
    public bool starter;
    public Image targetImage;
    public Color newColor;

    public SkillDisplay skiller;

    void Start(){
        skilly = originSkill.gameObject.GetComponent<SkillData>();
        starter = true;
        skiller = FindObjectOfType<SkillDisplay>();
        skillName.text = skilly.skillName;
        targetImage =  GetComponent<Image>();
        //skillDescription.text = skilly.skillDescription;
    }
    public void ChangeSource(GameObject source){
        originSource = source;
        originStats = originSource.GetComponent<UnitStats>();
        

    }

    void Update(){
        if(originStats != null){
            if(originStats.MPCurrent > originSkill.GetComponent<SkillData>().manaCost){
                targetImage.color = Color.green;
            }
            else{
                targetImage.color = Color.red;
            }
        }
    }
    public void ChangeSkill(GameObject skilling){
        originSkill = skilling; 
    }
    public void ChangeName(string texting){
        skillName.text = texting;
    }

    public void ChangeDescription(string texting){
        skillDescription.text = texting;
    }

    public void AddSkillMachine(){
        StateTurnMachine stateMachine = FindObjectOfType<StateTurnMachine>();
        originStats = originSource.GetComponent<UnitStats>();

        if(originStats.MPCurrent < skilly.manaCost){
            Debug.Log("Not enough MP");
        }
        else{
            stateMachine.selectingSkill(originSkill);

        }

    }
    public void Lala()
    {
        if (starter && skiller != null && originSkill != null)
        {
            skiller.skillObject = originSkill;  
        }
    }
}
