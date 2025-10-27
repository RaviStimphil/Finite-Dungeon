using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagedEffects : MonoBehaviour
{
    public float[] numbers;
    public string[] terms; 
    public string effectName;
    
    // Start is called before the first frame update
    public void InflictEffect(GameObject source, GameObject target, int skillDamage)
    {
        // Implement the logic for the bonus effect here
        // You can access components, modify stats, etc.

        switch(effectName){
            case "BonusTrueDamage":
                TrueDamage((int) numbers[0], terms[0], target, source);
                break;
            case "SelfDamage":
                TrueDamage((int) numbers[0], terms[0], source, source);
                break;
            case "RecoilDamage":
                TrueDamage((int) Mathf.Round(skillDamage * numbers[0]), terms[0], source, source);
                break;
            case "CounterAttack":
                FollowupAttack((int) numbers[0], terms[0], target, source);
                break;
            default:
                break;
        }
    }

    public void TrueDamage(int value, string type, GameObject victim, GameObject causer){
        //Debug.Log($"Applying damage: {totalValue(value,type,causer)}");
        victim.GetComponent<UnitStats>().HPCurrent -= totalValue(value,type,causer);
    }

    public void FollowupAttack(int value, string type, GameObject victim, GameObject causer){
        Debug.Log($"Damage Countered: {totalValue(value, type, causer)}");
        DealDamage(victim, causer, totalValue(value, type, causer));
    }

    public int totalValue(int values, string types, GameObject victim){
        int finalValue = 0;
        UnitStats entity = victim.gameObject.GetComponent<UnitStats>();
       
        switch (types){
            case "maxHP":
                finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().HPStat * values / 100);
                break;
            case "maxMP":
                finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().MPStat * values / 100);
                break;
            case "STR":
                finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().STRStat * values / 100);
                break;
            case "INT":
                finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().INTStat * values / 100);
                break;
            case "DEF":
                finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().DEFStat * values / 100);
                break;
            case "SPR":
                finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().SPRStat * values / 100);
                break;
            case "AGI":
                finalValue = (int)Mathf.Round(entity.GetComponent<UnitStats>().AGIStat * values / 100);
                break;
            default:
                // Handle other cases or provide a default behavior
                finalValue += values;
                break;
        }
        return finalValue;
    }
    public void DealDamage(GameObject target, GameObject source, int damageAmount){
        /*rawDamage = (int) Mathf.Round(source.GetComponent<BaseHero>().STRStat * statModifier);
        rawDefense = (int) Mathf.Round(target.GetComponent<BaseEnemy>().DEFStat * 1.0f);
        totalDamage = rawDamage - rawDefense;*/
        int totalDamage = 0;
        totalDamage = damageAmount;
        target.GetComponent<InteractingUnits>().takeDamage(totalDamage, source); 
        target.GetComponent<UnitStats>().HPCurrent -= totalDamage;
    }

}
