using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
public class SkillTest : MonoBehaviour
{
    public GameObject source;
    public GameObject target;
    public int rawDamage;
    public int rawDefense;
    public int totalDamage;
    public float statModifier;
    public List<int> targetNumbers;
    public List<string> targetModifiers;
    public List<int> sourceNumbers;
    public List<string> sourceModifiers;
    

    public int totalValue(List<int> values, List<string> types, bool isTarget){
        int finalValue = 0;
        UnitStats entity = target.gameObject.GetComponent<UnitStats>();
        if(isTarget){
            entity = target.gameObject.GetComponent<UnitStats>();
        }
        else{
            entity = source.gameObject.GetComponent<UnitStats>();
        }
        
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
    public void DealDamage(){
        /*rawDamage = (int) Mathf.Round(source.GetComponent<BaseHero>().STRStat * statModifier);
        rawDefense = (int) Mathf.Round(target.GetComponent<BaseEnemy>().DEFStat * 1.0f);
        totalDamage = rawDamage - rawDefense;
        // I need to keep the damage from target and damage from source more separate. 
        totalDamage = totalValue(targetNumbers,targetModifiers, true) + totalValue(sourceNumbers,sourceModifiers, false);
        target.GetComponent<InteractingUnits>().takeDamage(totalDamage, source); 
        ApplyBonusEffects(source, target, totalDamage);
        target.GetComponent<UnitStats>().HPCurrent -= totalDamage;
    }

    private void ApplyBonusEffects(GameObject source, GameObject target, int skillDamage)
    {
        // Get all BonusEffect components attached to the skill GameObject
        SkillEffects[] bonusEffects = GetComponents<SkillEffects>();

        // Apply each bonus effect
        foreach (SkillEffects bonusEffect in bonusEffects)
        {
            bonusEffect.ApplyEffect(source, target, skillDamage);
        }
    }

    public void GrabSource(GameObject entity){
        source = entity;
    }
    public void GrabTarget(GameObject entity){
        target = entity;
    } 
}
*/