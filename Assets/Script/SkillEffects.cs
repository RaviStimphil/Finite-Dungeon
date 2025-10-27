using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillEffects : MonoBehaviour
{
    public float[] numbers;
    public string[] terms;
    public bool[] align;
    public float defensePercent;
    public int defenseIgnore;  
    public string effectName;
    public string effectCondition;
    public int skillRank;
    public string statName;
    public bool targetAlly;
    public float conditionJudge;
    public bool reverseCondition;
    public bool oneTime;
    public bool isBasicAttack;
    public bool isPhysical;

    public void ApplyEffect(GameObject source, GameObject target, int skillDamage, List<string> weaponTypes, int rank){   
        
        skillRank = rank;
        //Debug.Log(skillCondition(source, target, effectCondition, conditionJudge, reverseCondition));
        if(skillCondition(source, target, effectCondition, conditionJudge, reverseCondition)){
            switch (effectName){
                case "BasicAttack":
                    BasicDamage(numbers, terms, align, target, source);
                    break;
                case "DirectDamage":
                    DealDamage(numbers, terms, align, target, source, weaponTypes);
                    break;
                case "DirectHeal":
                    HealDamage(numbers, terms, align, target, source);
                    break;
                case "DebuffTarget":
                    BuffStat(numbers, terms, align, target, source, statName);
                    break;
                case "BuffSelf":
                    BuffStat(numbers, terms, align, source, source, statName);
                    break;
                case "SelfDamage":
                    DealDamage(numbers, terms, align, source, source, weaponTypes);
                    break;
                default:
                    break;
            }
        }
    }

    public void SpecialApplyEffect(GameObject source, GameObject target, List<string> weaponTypes, int rank, string filler){
        switch(effectName){
            case "ElementWeapon":
                DamageChange(source, filler);
                break;
        }
    }

    public bool skillCondition(GameObject source, GameObject target, string conditionName, float decider, bool reverse){
        bool skillWorks = true; // Assume the skill doesn't work by default
        UnitStats targetUnit = target.GetComponent<UnitStats>();
        UnitStats sourceUnit = source.GetComponent<UnitStats>();
        
        float currentHPPercent = 0f;

        switch(conditionName){
            case "targetHPPercent":
                currentHPPercent = (float)targetUnit.HPCurrent / targetUnit.HPClone;
                if(currentHPPercent <= decider){
                    skillWorks = true;
                }else{
                    skillWorks = false;
                }
                break;
            case "sourceHPPercent":
                currentHPPercent = (float)sourceUnit.HPCurrent / sourceUnit.HPClone;
                if(currentHPPercent <= decider){
                    skillWorks = true;
                }else{
                    skillWorks = false;
                }
                break;
            case "sourceFaster":
                if(targetUnit.actionPoints > 0){
                    skillWorks = true;
                }else{
                    skillWorks = false;
                }
                break;
            default:
                // Handle default case if needed
                break;
        }

        if(reverse){
            skillWorks = !skillWorks; // Reverse the skill condition
        }

        Debug.Log($"Skill condition '{conditionName}': Current HP Percent = {currentHPPercent}, Decider = {decider}, Skill works: {skillWorks}");
        return skillWorks;
    }

    public int totalValue(float[] values, string[] types, bool[] isTarget, GameObject target, GameObject source)
    {
        int finalValue = 0;
        UnitStats entity;
        
        for (int i = 0; i < values.Length; i++)
        {
            entity = isTarget[i] ? target.GetComponent<UnitStats>() : source.GetComponent<UnitStats>();
            
            switch (types[i])
            {
                case "maxHP":
                    finalValue = Mathf.RoundToInt(entity.HPStat * values[i] / 100);
                    break;
                case "maxMP":
                    finalValue = Mathf.RoundToInt(entity.MPStat * values[i] / 100);
                    break;
                case "STR":
                    finalValue = Mathf.RoundToInt(entity.STRStat * values[i] / 100);
                    break;
                case "INT":
                    finalValue = Mathf.RoundToInt(entity.INTStat * values[i] / 100);
                    break;
                case "DEF":
                    finalValue = Mathf.RoundToInt(entity.DEFStat * values[i] / 100);
                    break;
                case "SPR":
                    finalValue = Mathf.RoundToInt(entity.SPRStat * values[i] / 100);
                    break;
                case "AGI":
                    finalValue = Mathf.RoundToInt(entity.AGIStat * values[i] / 100);
                    break;
                default:
                    finalValue += Mathf.RoundToInt(values[i]);
                    break;
            }
        }
        return finalValue;
    }

    public void BuffStat(float[] values, string[] types, bool[] isTarget, GameObject target, GameObject source, string targetStat){
        int totalDamage = totalValue(values, types, isTarget, target, source);
        UnitStats targetUnit = target.GetComponent<UnitStats>();
        Debug.Log("Picking a debuff");
        switch(targetStat) {
            case "STR":
                targetUnit.STRClone += totalDamage;
                break;
            case "DEF":
                targetUnit.DEFClone += totalDamage;
                break;
            case "INT":
                targetUnit.INTClone += totalDamage;
                break;
            case "SPR":
                targetUnit.SPRClone += totalDamage;
                break;
            case "AGI":
                targetUnit.AGIClone += totalDamage;
                break;
            case "HP":
                targetUnit.HPClone += totalDamage;
                break;
            case "MP":
                targetUnit.MPClone += totalDamage;
                break;
            default:
                Debug.Log("Nothing was picked");
                // Handle invalid or unrecognized targetStat
                break;
        }
    }

    public void BasicDamage(float[] values, string[] types, bool[] isTarget, GameObject target, GameObject source){
        //int totalDamage = totalValue(values, types, isTarget, target, source);
        int totalDamage = 0;
        int rankAmount = 0;
        int rankDamage = 0;
        UnitStats sourceStat = source.GetComponent<UnitStats>();
        UnitStats targetStat = target.GetComponent<UnitStats>();
        if(!sourceStat.siding){
            BaseHero heroBase = source.GetComponent<BaseHero>();
            rankAmount = GetRank(heroBase, sourceStat.damageWeapon);

            switch(rankAmount){
                case 2:
                    rankDamage = 2;
                break;
                case 3: 
                    rankDamage = 4;
                break;
                case 4:
                    rankDamage = 8;
                break;
                case 5:
                    rankDamage = 12;
                break;
                default:
                    rankDamage = 0;
                break; 
            }
            if(sourceStat.damageWeapon == "Fire" || sourceStat.damageWeapon == "Water" || sourceStat.damageWeapon == "Light" || sourceStat.damageWeapon == "Dark"){
                totalDamage = sourceStat.STRClone - targetStat.SPRClone + rankAmount;
            }
            else if(sourceStat.damageWeapon == "Fist"){
                totalDamage = (int) Mathf.Floor(sourceStat.STRClone * (1.0f + 0.25f * (rankAmount - 1))) - targetStat.DEFClone;
            }
            else{
                totalDamage = sourceStat.STRClone - targetStat.DEFClone + rankAmount;
            }
            totalDamage = totalDamage + sourceStat.basicBonusDamage;
            if(totalDamage < 0){
                totalDamage = 0;
            }
            if (targetStat.weaponWeaknesses.Contains(sourceStat.damageWeapon)){
                Debug.Log(sourceStat.damageWeapon);
                totalDamage *= 2; // Apply super effective damage if the equipped weapon matches the skill's weapon type
            }
            
            
        }
        else{
            totalDamage = totalValue(values, types, isTarget, target, source);
            if(isPhysical){
                totalDamage -= targetStat.DEFClone;
            }
            else{
                totalDamage -= targetStat.SPRClone;
            }

            if(totalDamage < 0){
                totalDamage = 0;
            }
        }
        target.GetComponent<InteractingUnits>().takeDamage(totalDamage, source);
        target.GetComponent<UnitStats>().HPCurrent -= totalDamage;
    }
    public void DealDamage(float[] values, string[] types, bool[] isTarget, GameObject target, GameObject source, List<string> weaponTypes){
        UnitStats targetUnit = target.GetComponent<UnitStats>();
        UnitStats sourceUnit = source.GetComponent<UnitStats>();
        int totalDamage = totalValue(values, types, isTarget, target, source);
        int defensePierce = defenseIgnore;
        float defensePenetration = defensePercent;
        int bestDamage = 0;
        bestDamage = 0;
        
        

        string weaponDamageType = sourceUnit.damageWeapon;
        if (!sourceUnit.siding)
        {
            
            BaseHero skillSource = source.GetComponent<BaseHero>();
            
            for(int i = 0; i < weaponTypes.Count; i++)
            {
                int someDamage = totalDamage;
                switch (weaponTypes[i])
                {
                    case "Sword":
                    case "Spear":
                    case "Axe":
                    case "Bow":
                    case "Dagger":
                    case "Fist":
                        if (GetRank(skillSource, weaponTypes[i]) >= skillRank){
                            if(weaponDamageType == "Fire" || weaponDamageType == "Water" || weaponDamageType == "Light" || weaponDamageType == "Dark"){
                                if(targetUnit.SPRStat <= 0){
                                    defensePierce = 0;
                                    defensePenetration = 1;
                                }    
                                else if(defensePierce - targetUnit.SPRStat < 0){
                                    defensePierce = targetUnit.SPRStat;
                                }
                                someDamage = (int) Mathf.Floor(someDamage - (targetUnit.SPRStat - defensePierce) * defensePenetration);
                            }
                            else{
                                if(targetUnit.DEFStat <= 0){
                                    defensePierce = 0;
                                    defensePenetration = 1;
                                }    
                                else if(defensePierce - targetUnit.DEFStat < 0){
                                    defensePierce = targetUnit.DEFStat;
                                }
                                someDamage = (int) Mathf.Floor(someDamage - (targetUnit.DEFStat - defensePierce) * defensePenetration);
                            }
                            
                            someDamage = (int) Mathf.Floor((someDamage * targetUnit.damageInputMultipler * sourceUnit.damageOutputMultipler));
                            someDamage = someDamage + targetUnit.damageInputAddition + sourceUnit.damageOutputAddition;
                            //Debug.Log(weaponTypes[i]);
                            if (targetUnit.weaponWeaknesses.Contains(weaponDamageType)){
                                //Debug.Log(weaponTypes[i]);
                                someDamage *= 2; // Apply super effective damage if the equipped weapon matches the skill's weapon type
                            }

                            break;
                        }
                        break;
                    case "Fire":
                    case "Water":
                    case "Light":
                    case "Dark":
                        if (GetRank(skillSource, weaponTypes[i]) >= skillRank)
                        {
                            if(targetUnit.SPRStat <= 0){
                                defensePierce = 0;
                                defensePenetration = 1;
                            }    
                            else if(defensePierce - targetUnit.SPRStat < 0){
                                defensePierce = targetUnit.SPRStat;
                            }
                            someDamage = (int) Mathf.Floor(someDamage - (targetUnit.SPRStat - defensePierce) * defensePenetration);
                            someDamage = (int) Mathf.Floor((someDamage * targetUnit.damageInputMultipler * sourceUnit.damageOutputMultipler));
                            someDamage = someDamage + targetUnit.damageInputAddition + sourceUnit.damageOutputAddition;
                            if (weaponTypes[i] == weaponDamageType && targetUnit.weaponWeaknesses.Contains(weaponDamageType)){
                                //Debug.Log(weaponTypes[i]);
                                someDamage *= 2; // Apply super effective damage if the equipped weapon matches the skill's weapon type
                            }
                            else if (weaponTypes[i] == weaponDamageType && targetUnit.weaponWeaknesses.Contains("Fire")){
                                //Debug.Log(weaponTypes[i]);
                                someDamage *= 2; // Apply super effective damage if the equipped weapon matches the skill's weapon type
                            }
                            else if (weaponTypes[i] == weaponDamageType && targetUnit.weaponWeaknesses.Contains("Water")){
                                //Debug.Log(weaponTypes[i]);
                                someDamage *= 2; // Apply super effective damage if the equipped weapon matches the skill's weapon type
                            }
                            else if (weaponTypes[i] == weaponDamageType && targetUnit.weaponWeaknesses.Contains("Light")){
                                //Debug.Log(weaponTypes[i]);
                                someDamage *= 2; // Apply super effective damage if the equipped weapon matches the skill's weapon type
                            }
                            else if (weaponTypes[i] == weaponDamageType && targetUnit.weaponWeaknesses.Contains("Dark")){
                                //Debug.Log(weaponTypes[i]);
                                someDamage *= 2; // Apply super effective damage if the equipped weapon matches the skill's weapon type
                            }

                            
                            break;
                        }
                        break;
                    default:
                        break;
                }

                if(someDamage > bestDamage)
                {
                    bestDamage = someDamage;
                    //Debug.Log(bestDamage);
                }
            }
            
            
        }
        else{

        }
        PassiveManager sourcePassiveManager = source.GetComponent<PassiveManager>();
        List<PassiveEffects> sourcePassives = new List<PassiveEffects>();
        if (sourcePassiveManager != null)
        {
            
            foreach (GameObject go in sourcePassiveManager.unitPassives)
            {
                PassiveEffects pe = go.GetComponent<PassiveEffects>();
                if (pe != null)
                {
                    sourcePassives.Add(pe);
                }
            }

            // Now you can work with sourcePassives
        }
        else
        {
            Debug.LogWarning("No PassiveManager found on the source GameObject");
        }

        PassiveManager targetPassiveManager = target.GetComponent<PassiveManager>();
        List<PassiveEffects> targetPassives = new List<PassiveEffects>();
        if (targetPassiveManager != null)
        {
            
            
            foreach (GameObject go in targetPassiveManager.unitPassives)
            {
                PassiveEffects pe = go.GetComponent<PassiveEffects>();
                if (pe != null)
                {
                    targetPassives.Add(pe);
                }
            }

            // Now you can work with sourcePassives
        }
        else
        {
            Debug.LogWarning("No PassiveManager found on the source GameObject");
        }
        


        foreach (PassiveEffects sourcePassive in sourcePassives)
        {
            if(sourcePassive.passiveProc.Contains("dealingDamage")){
                sourcePassive.ApplyEffect(source, target);
            }
          
            
        }
        target.GetComponent<UnitStats>().HPCurrent -= bestDamage;
        foreach (PassiveEffects targetPassive in targetPassives)
        {
            if(targetPassive.passiveProc.Contains("takingDamage")){
                targetPassive.ApplyEffect(target, source);
            }
          
            
        }
        target.GetComponent<InteractingUnits>().takeDamage(bestDamage, source);
        
    }

    public void HealDamage(float[] values, string[] types, bool[] isTarget, GameObject target, GameObject source){
        UnitStats targetUnit = target.GetComponent<UnitStats>();
        UnitStats sourceUnit = source.GetComponent<UnitStats>();
        int totalDamage = totalValue(values, types, isTarget, target, source);

        totalDamage = (int) Mathf.Floor(totalDamage * targetUnit.healInputMultipler * sourceUnit.healOutputMultipler);
        
        Debug.Log("About to heala");
        target.GetComponent<InteractingUnits>().takeDamage(totalDamage, source);
        target.GetComponent<UnitStats>().HPCurrent += totalDamage;
        if(targetUnit.HPCurrent > targetUnit.HPClone){
            Debug.Log("Too much HP burh");
            targetUnit.HPCurrent = targetUnit.HPClone;
        } 
    }

    public void DamageChange(GameObject source, string element){
        UnitStats sourceUnit = source.GetComponent<UnitStats>();
        switch(element){
            case "Fire":
                sourceUnit.damageWeapon = "Fire";
                break;
            case "Water":
                sourceUnit.damageWeapon = "Water";
                break;
            case "Light":
                sourceUnit.damageWeapon = "Light";
                break;
            case "Dark":
                sourceUnit.damageWeapon = "Dark";
                break;
            case "Physical":
                sourceUnit.damageWeapon = sourceUnit.equippedWeapon;
                break;
        }
    }


    private int GetRank(BaseHero hero, string weaponType){
        switch (weaponType)
        {
            case "Sword":
                return hero.SwordRank;
            case "Spear":
                return hero.SpearRank;
            case "Axe":
                return hero.AxeRank;
            case "Bow":
                return hero.BowRank;
            case "Dagger":
                return hero.DaggerRank;
            case "Fire":
                return hero.FireRank;
            case "Water":
                return hero.WaterRank;
            case "Light":
                return hero.LightRank;
            case "Dark":
                return hero.DarkRank;
            case "Fist":
                return hero.FistRank;
            default:
                return 0;
        }
    }
}
