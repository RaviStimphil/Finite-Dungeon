using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DisplayHeroStats : MonoBehaviour
{
    public GameObject currentCharacter;

    public int statSwitch;

    public TMP_Text NameText;
    public TMP_Text TitleText;

    public TMP_Text LevelText;
    public TMP_Text EXPText;

    public TMP_Text HPText;
    public TMP_Text MPText;
    public TMP_Text STRText;
    public TMP_Text DEFText;
    public TMP_Text INTText;
    public TMP_Text SPRText;
    public TMP_Text AGIText;

    public TMP_Text SwordText;
    public TMP_Text SpearText;
    public TMP_Text AxeText;
    public TMP_Text DaggerText;
    public TMP_Text BowText;
    public TMP_Text FireText;
    public TMP_Text WaterText;
    public TMP_Text LightText;
    public TMP_Text DarkText;
    public TMP_Text FistText;

    public TMP_Text RankPointText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UnitStats unitHero = currentCharacter.gameObject.GetComponent<UnitStats>();
        BaseHero baseHero = currentCharacter.gameObject.GetComponent<BaseHero>();

        // Update the TMP_Text components with the stat values

        TitleText.text = baseHero.characterTitle; 

        /*if(statSwitch == 0){
            HPText.text = "HP Stat: " + unitHero.HPStat.ToString();
            MPText.text = "MP Stat: " + unitHero.MPStat.ToString();
            STRText.text = "STR Stat: " + unitHero.STRStat.ToString();
            DEFText.text = "DEF Stat: " + unitHero.DEFStat.ToString();
            INTText.text = "INT Stat: " + unitHero.INTStat.ToString();
            SPRText.text = "SPR Stat: " + unitHero.SPRStat.ToString();
            AGIText.text = "AGI Stat: " + unitHero.AGIStat.ToString();

            // Weapon/Elemental Ranks
            SwordText.text = "Sword Rank: " + baseHero.SwordRank.ToString();
            SpearText.text = "Spear Rank: " + baseHero.SpearRank.ToString();
            AxeText.text = "Axe Rank: " + baseHero.AxeRank.ToString();
            DaggerText.text = "Dagger Rank: " + baseHero.DaggerRank.ToString();
            BowText.text = "Bow Rank: " + baseHero.BowRank.ToString();
            FireText.text = "Fire Rank: " + baseHero.FireRank.ToString();
            WaterText.text = "Water Rank: " + baseHero.WaterRank.ToString();
            LightText.text = "Light Rank: " + baseHero.LightRank.ToString();
            DarkText.text = "Dark Rank: " + baseHero.DarkRank.ToString();
            FistText.text = "Fist Rank: " + baseHero.FistRank.ToString();
        }
        else if(statSwitch == 1){
            MPText.text = "MP Growth: " + baseHero.MPGrowth.ToString();
            HPText.text = "HP Growth: " + baseHero.HPGrowth.ToString();
            STRText.text = "STR Growth: " + baseHero.STRGrowth.ToString();
            DEFText.text = "DEF Growth: " + baseHero.DEFGrowth.ToString();
            INTText.text = "INT Growth: " + baseHero.INTGrowth.ToString();
            SPRText.text = "SPR Growth: " + baseHero.SPRGrowth.ToString();
            AGIText.text = "AGI Growth: " + baseHero.AGIGrowth.ToString();

            // Weapon/Elemental Growths
            SwordText.text = "Sword Growth: " + baseHero.SwordGrowth.ToString();
            SpearText.text = "Spear Growth: " + baseHero.LanceGrowth.ToString();
            AxeText.text = "Axe Growth: " + baseHero.AxeGrowth.ToString();
            DaggerText.text = "Dagger Growth: " + baseHero.DaggerGrowth.ToString();
            BowText.text = "Bow Growth: " + baseHero.BowGrowth.ToString();
            FireText.text = "Fire Growth: " + baseHero.FireGrowth.ToString();
            WaterText.text = "Water Growth: " + baseHero.WaterGrowth.ToString();
            LightText.text = "Light Growth: " + baseHero.LightGrowth.ToString();
            DarkText.text = "Dark Growth: " + baseHero.DarkGrowth.ToString();
            FistText.text = "Fist Growth: " + baseHero.FistGrowth.ToString();
        }*/

        HPText.text = "HP Stat: " + unitHero.HPStat.ToString() + " (" + baseHero.HPGrowth.ToString() + "%)";
        MPText.text = "MP Stat: " + unitHero.MPStat.ToString() + " (" + baseHero.MPGrowth.ToString() + "%)";
        STRText.text = "STR Stat: " + unitHero.STRStat.ToString() + " (" + baseHero.STRGrowth.ToString() + "%)";
        DEFText.text = "DEF Stat: " + unitHero.DEFStat.ToString() + " (" + baseHero.DEFGrowth.ToString() + "%)";
        INTText.text = "INT Stat: " + unitHero.INTStat.ToString() + " (" + baseHero.INTGrowth.ToString() + "%)";
        SPRText.text = "SPR Stat: " + unitHero.SPRStat.ToString() + " (" + baseHero.SPRGrowth.ToString() + "%)";
        AGIText.text = "AGI Stat: " + unitHero.AGIStat.ToString() + " (" + baseHero.AGIGrowth.ToString() + "%)";

        // Weapon/Elemental Ranks
        SwordText.text = "Sword Rank: " + RankDisplay(baseHero.SwordRank) + " (" + baseHero.SwordGrowth.ToString() + "%)";
        SpearText.text = "Spear Rank: " + RankDisplay(baseHero.SpearRank) + " (" + baseHero.LanceGrowth.ToString() + "%)";
        AxeText.text = "Axe Rank: " + RankDisplay(baseHero.AxeRank) + " (" + baseHero.AxeGrowth.ToString() + "%)";
        DaggerText.text = "Dagger Rank: " + RankDisplay(baseHero.DaggerRank) + " (" + baseHero.DaggerGrowth.ToString() + "%)";
        BowText.text = "Bow Rank: " + RankDisplay(baseHero.BowRank) + " (" + baseHero.BowGrowth.ToString() + "%)";
        FireText.text = "Fire Rank: " + RankDisplay(baseHero.FireRank) + " (" + baseHero.FireGrowth.ToString() + "%)";
        WaterText.text = "Water Rank: " + RankDisplay(baseHero.WaterRank) + " (" + baseHero.WaterGrowth.ToString() + "%)";
        LightText.text = "Light Rank: " + RankDisplay(baseHero.LightRank) + " (" + baseHero.LightGrowth.ToString() + "%)";
        DarkText.text = "Dark Rank: " + RankDisplay(baseHero.DarkRank) + " (" + baseHero.DarkGrowth.ToString() + "%)";
        FistText.text = "Fist Rank: " + RankDisplay(baseHero.FistRank) + " (" + baseHero.FistGrowth.ToString() + "%)";
        
        LevelText.text = "Level: " + unitHero.level.ToString();
        EXPText.text = "EXP: " + unitHero.EXP.ToString();
        RankPointText.text = "Rank Points: " + unitHero.rankPoints.ToString();
    }

    public void UpdateCharacter(){

    }

    public string RankDisplay(int rankNumber){
        switch(rankNumber){
            case 0:
                return "F";
                break;
            case 1:
                return "E";
                break;
            case 2:
                return "D";
                break;
            case 3:
                return "C";
                break;
            case 4:
                return "B";
                break;
            case 5:
                return "A";
                break;
            case 6:
                return "S";
                break;
           default:
                return "G";
                break;

        }
    }

    public void SwitchDisplay(){
        statSwitch++;
        if(statSwitch > 1){
            statSwitch = 0;
        }
    }
    public void UpgradeRank(string rankType){
        currentCharacter.GetComponent<BaseHero>().rankIncrease(rankType);
    }
}
