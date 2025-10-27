using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemData : MonoBehaviour
{
    //0 if not a skill scroll
    public int skillScrollRank; 
    public int price;
    public string itemName;
    public GameObject skillObject;
    public enum itemEffect{
        skillLearn,
        rankUp,
        rankSet,
        none
    };
    public itemEffect effectType;
    public int rankAmount;

    public void ItemExecute(GameObject target, string rankType){
        BaseHero ranker = target.GetComponent<BaseHero>();
        switch(effectType){
            case itemEffect.skillLearn:
                target.GetComponent<UnitSkillList>().AddSkill(skillObject);
                break;
            case itemEffect.rankUp:
                
                switch(rankType){
                    case "Sword":
                        ranker.SwordRank += rankAmount;
                        break;
                    case "Lance":
                        ranker.SpearRank += rankAmount;
                        break;
                    case "Axe":
                        ranker.AxeRank += rankAmount;
                        break;
                    case "Bow":
                        ranker.BowRank += rankAmount;
                        break;
                    case "Dagger":
                        ranker.DaggerRank += rankAmount;
                        break;
                    case "Fire":
                        ranker.FireRank += rankAmount;
                        break;
                    case "Water":
                        ranker.WaterRank += rankAmount;
                        break;
                    case "Light":
                        ranker.LightRank += rankAmount;
                        break;
                    case "Dark":
                        ranker.DarkRank += rankAmount;
                        break;
                    case "Fist":
                        ranker.FistRank += rankAmount;
                        break;
                    default:
                        Debug.LogError("Unknown rank type");
                        break;
                }
                break;
            case itemEffect.rankSet: 
                
                switch(rankType){
                    case "Sword":
                        ranker.SwordRank = (int) Mathf.Max(ranker.SwordRank, rankAmount);
                        break;
                    case "Lance":
                        ranker.SpearRank = (int) Mathf.Max(ranker.SpearRank, rankAmount);
                        break;
                    case "Axe":
                        ranker.AxeRank = (int) Mathf.Max(ranker.AxeRank, rankAmount);
                        break;
                    case "Bow":
                        ranker.BowRank = (int) Mathf.Max(ranker.BowRank, rankAmount);
                        break;
                    case "Dagger":
                        ranker.DaggerRank = (int) Mathf.Max(ranker.DaggerRank, rankAmount);
                        break;
                    case "Fire":
                        ranker.FireRank = (int) Mathf.Max(ranker.FireRank, rankAmount);
                        break;
                    case "Water":
                        ranker.WaterRank = (int) Mathf.Max(ranker.WaterRank, rankAmount);
                        break;
                    case "Light":
                        ranker.LightRank = (int) Mathf.Max(ranker.LightRank, rankAmount);
                        break;
                    case "Dark":
                        ranker.DarkRank = (int) Mathf.Max(ranker.DarkRank, rankAmount);
                        break;
                    case "Fist":
                        ranker.FistRank = (int) Mathf.Max(ranker.FistRank, rankAmount);
                        break;
                    default:
                        Debug.LogError("Unknown rank type");
                        break;
                }
                break;
            case itemEffect.none:
                
                break;
        }
    }
}
