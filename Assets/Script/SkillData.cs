using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillData : MonoBehaviour
{
    public string skillName;
    public string skillDescription;
    
    public GameObject sourceObject;
    public GameObject targetObject;

    public List<int> valueNum;
    public List<string> valueType;
    public List<bool> valueSource;

    public List<string> weaponTypes;
    public int weaponRank;

    public string beforeTarget;
    public string beforeTargetInfo;
    public GameObject bonusEffectList;

    public int sourceAmount;
    public int targetAmount;
    
    public string defenseStat;
    public int defenseValue;
    public float ignoreValueMultipler = 1;
    public int ignoreValueAddition;
    public bool stunCheck; 

    public string targetType;
    public int randomTargetAmount;
    public int additionalTargetAmount = 1;
    
    public int actionCost = 1;
    public int manaCost;

    


    void Start(){
        sourceAmount = totalValue(valueNum, valueType);

        //weaponTypes;
        //weaponRank;
        //bonusEffectList;
        //skillName;
        //skillDescription;


    }

    public int totalValue(List<int> values, List<string> types){
        int finalValue = 0;
        UnitStats entity = sourceObject.gameObject.GetComponent<UnitStats>();

        
        for(int i = 0; i < values.Count; i++){
            switch (types[i]){
                case "maxHP":
                    finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().HPStat * values[i] / 100);
                    break;
                case "maxMP":
                    finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().MPStat * values[i] / 100);
                    break;
                case "STR":
                    finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().STRStat * values[i] / 100);
                    break;
                case "INT":
                    finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().INTStat * values[i] / 100);
                    break;
                case "DEF":
                    finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().DEFStat * values[i] / 100);
                    break;
                case "SPR":
                    finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().SPRStat * values[i] / 100);
                    break;
                case "AGI":
                    finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().AGIStat * values[i] / 100);
                    break;
                default:
                    // Handle other cases or provide a default behavior
                    finalValue += values[i];
                    break;
            }
            
        }
        return finalValue;
    }

    private void ApplyBonusEffects(GameObject source, GameObject target, int skillDamage)
    {
        // Get all BonusEffect components attached to the skill GameObject
        SkillEffects[] bonusEffects = GetComponents<SkillEffects>();
        UnitStats targetUnit = target.GetComponent<UnitStats>();
        UnitStats sourceUnit = source.GetComponent<UnitStats>();
        // Apply each bonus effect
        foreach (SkillEffects bonusEffect in bonusEffects)
        {
            if(!bonusEffect.oneTime){
                if(bonusEffect.targetAlly == true && sourceUnit.siding == targetUnit.siding){
                    bonusEffect.ApplyEffect(source, target, skillDamage, weaponTypes, weaponRank);
                }
                else if(bonusEffect.targetAlly == false && sourceUnit.siding != targetUnit.siding){
                    bonusEffect.ApplyEffect(source, target, skillDamage, weaponTypes, weaponRank);
                }
            }
            
        }
    }

    private void ApplyOneTimeEffects(GameObject source, GameObject target, int skillDamage)
    {
        // Get all BonusEffect components attached to the skill GameObject
        SkillEffects[] bonusEffects = GetComponents<SkillEffects>();
        UnitStats targetUnit = target.GetComponent<UnitStats>();
        UnitStats sourceUnit = source.GetComponent<UnitStats>();
        // Apply each bonus effect
        foreach (SkillEffects bonusEffect in bonusEffects)
        {
            if(bonusEffect.oneTime){
                if(bonusEffect.targetAlly == true && sourceUnit.siding == targetUnit.siding){
                    bonusEffect.ApplyEffect(source, target, skillDamage, weaponTypes, weaponRank);
                    target.GetComponent<InteractingUnits>().takeDamage(1, source);
                }
                else if(bonusEffect.targetAlly == false && sourceUnit.siding != targetUnit.siding){
                    bonusEffect.ApplyEffect(source, target, skillDamage, weaponTypes, weaponRank);
                    target.GetComponent<InteractingUnits>().takeDamage(1, source);
                }
            }
            
        }
    }

    private void SpecialApplyBonusEffects(GameObject source, GameObject target, string type){
        SkillEffects[] bonusEffects = GetComponents<SkillEffects>();
        UnitStats targetUnit = target.GetComponent<UnitStats>();
        UnitStats sourceUnit = source.GetComponent<UnitStats>();
        // Apply each bonus effect
        foreach (SkillEffects bonusEffect in bonusEffects)
        {
            
            if(bonusEffect.targetAlly == false){
                Debug.Log("IT'S WORKKINGG IT'S WORKINGG!!");
                bonusEffect.SpecialApplyEffect(source, target, weaponTypes, weaponRank, type);
                target.GetComponent<InteractingUnits>().takeDamage(1, source);
            }
                
            
            
        }
    }
    public void skillCost(GameObject source, GameObject target){
        ApplyOneTimeEffects(source, target, 1);
        SpecialApplyBonusEffects(source, target, beforeTargetInfo);
        Debug.Log("Before actionPoints deduction: " + source.GetComponent<UnitStats>().actionPoints);
    
        // Subtract actionCost from actionPoints
        source.GetComponent<UnitStats>().actionPoints -= actionCost;
        if(actionCost > 0){
            source.GetComponent<UnitStats>().active = false;
        }
        
        source.GetComponent<InteractingUnits>().updateStats(source);
        Debug.Log("After actionPoints deduction: " + source.GetComponent<UnitStats>().actionPoints);

    }
    public void skillExecuted(GameObject source, GameObject target){
        ApplyBonusEffects(source, target, 1);
        target.GetComponent<InteractingUnits>().updateStats(source);
        
    }


    
}
