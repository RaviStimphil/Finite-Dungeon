using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseHero : MonoBehaviour
{

    public GameObject uniqueCharacter;
    public string characterName;
    public string characterTitle;

    public int HPGrowth;
    public int MPGrowth;
    public int STRGrowth;
    public int DEFGrowth;
    public int INTGrowth;
    public int SPRGrowth;
    public int AGIGrowth;

    public int SwordGrowth;
    public int LanceGrowth;
    public int AxeGrowth;
    public int BowGrowth;
    public int DaggerGrowth;
    public int FireGrowth;
    public int WaterGrowth;
    public int LightGrowth;
    public int DarkGrowth;
    public int FistGrowth;

    public int SwordBase;
    public int LanceBase;
    public int AxeBase;
    public int BowBase;
    public int DaggerBase;
    public int FireBase;
    public int WaterBase;
    public int LightBase;
    public int DarkBase;
    public int FistBase;

    public int SwordRank;
    public int SpearRank;
    public int AxeRank;
    public int BowRank;
    public int DaggerRank;
    public int FireRank;
    public int WaterRank;
    public int LightRank;
    public int DarkRank;
    public int FistRank;

    public List<string> scrolls;

    // Start is called before the first frame update
    void Start()
    {
        characterTitle = uniqueCharacter.GetComponent<InitialCharacter>().regionName; 

        HPGrowth = uniqueCharacter.GetComponent<InitialCharacter>().HPGrowth;
        MPGrowth = uniqueCharacter.GetComponent<InitialCharacter>().MPGrowth;
        STRGrowth = uniqueCharacter.GetComponent<InitialCharacter>().STRGrowth;
        DEFGrowth = uniqueCharacter.GetComponent<InitialCharacter>().DEFGrowth;
        INTGrowth = uniqueCharacter.GetComponent<InitialCharacter>().INTGrowth;
        SPRGrowth = uniqueCharacter.GetComponent<InitialCharacter>().SPRGrowth;
        AGIGrowth = uniqueCharacter.GetComponent<InitialCharacter>().AGIGrowth;

        SwordGrowth = uniqueCharacter.GetComponent<InitialCharacter>().SwordGrowth;
        LanceGrowth = uniqueCharacter.GetComponent<InitialCharacter>().LanceGrowth;
        AxeGrowth = uniqueCharacter.GetComponent<InitialCharacter>().AxeGrowth;
        BowGrowth = uniqueCharacter.GetComponent<InitialCharacter>().BowGrowth;
        DaggerGrowth = uniqueCharacter.GetComponent<InitialCharacter>().DaggerGrowth;
        FireGrowth = uniqueCharacter.GetComponent<InitialCharacter>().FireGrowth;
        WaterGrowth = uniqueCharacter.GetComponent<InitialCharacter>().WaterGrowth;
        LightGrowth = uniqueCharacter.GetComponent<InitialCharacter>().LightGrowth;
        DarkGrowth = uniqueCharacter.GetComponent<InitialCharacter>().DarkGrowth;
        FistGrowth = uniqueCharacter.GetComponent<InitialCharacter>().FistGrowth;

        SwordBase = uniqueCharacter.GetComponent<InitialCharacter>().SwordBase;
        LanceBase = uniqueCharacter.GetComponent<InitialCharacter>().LanceBase;
        AxeBase = uniqueCharacter.GetComponent<InitialCharacter>().AxeBase;
        BowBase = uniqueCharacter.GetComponent<InitialCharacter>().BowBase;
        DaggerBase = uniqueCharacter.GetComponent<InitialCharacter>().DaggerBase;
        FireBase = uniqueCharacter.GetComponent<InitialCharacter>().FireBase;
        WaterBase = uniqueCharacter.GetComponent<InitialCharacter>().WaterBase;
        LightBase = uniqueCharacter.GetComponent<InitialCharacter>().LightBase;
        DarkBase = uniqueCharacter.GetComponent<InitialCharacter>().DarkBase;
        FistBase = uniqueCharacter.GetComponent<InitialCharacter>().FistBase;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GainEXP(int EXPAmount){
        UnitStats unitStats = gameObject.GetComponent<UnitStats>();
        unitStats.EXP += EXPAmount;
        int currentLevel = unitStats.level;
        unitStats.level = Mathf.FloorToInt(Mathf.Pow(unitStats.EXP / 7f, 0.63f) + 1f);
        while(currentLevel < unitStats.level){
            LevelUp();
            currentLevel++;
        }
    }
    public void LevelUp() {
        UnitStats unitStats = gameObject.GetComponent<UnitStats>();
        unitStats.rankPoints += 1;
        if(unitStats.level % 10 == 0){
            unitStats.cheatRank += 1;
        }
        unitStats.HPStat = statIncrease(unitStats.HPStat, HPGrowth);
        unitStats.MPStat = statIncrease(unitStats.MPStat, MPGrowth);
        unitStats.STRStat = statIncrease(unitStats.STRStat, STRGrowth);
        unitStats.DEFStat = statIncrease(unitStats.DEFStat, DEFGrowth);
        unitStats.INTStat = statIncrease(unitStats.INTStat, INTGrowth);
        unitStats.SPRStat = statIncrease(unitStats.SPRStat, SPRGrowth);
        unitStats.AGIStat = statIncrease(unitStats.AGIStat, AGIGrowth);
    }

    public int statIncrease(int baseStat, int baseGrowth){
        int securedPoints = 0;
        int remainingPoints = baseGrowth;

        while(remainingPoints > 100){
            remainingPoints -= 100;
            securedPoints += 1;
        }
        int statRoller = Random.Range(0, 100);
        if (statRoller < remainingPoints)
        {
            baseStat += 1;
        }
        baseStat += securedPoints;

        return baseStat;
    }

    /*public void rankIncrease(int rankStat, int rankGrowth){
        UnitStats unitStats = gameObject.GetComponent<UnitStats>();
        int securedPoints = 0;
        int remainingPoints = rankGrowth;
        
        while(remainingPoints > 100){
            remainingPoints -= 100;
            securedPoints += 1;
        }
        int statRoller = Random.Range(0, 100);
        if (unitStats.cheatRank > 0 || statRoller < remainingPoints)
        {
            rankStat += 1;
            if(unitStats.cheatRank > 0){
                 unitStats.cheatRank -= 1;
            }
        }
        rankStat += securedPoints;
        unitStats.rankPoints -= 1;

        
    }*/

    public void rankIncrease(string rankType) {
        UnitStats unitStats = gameObject.GetComponent<UnitStats>();
        int rankStat = 0;
        int rankGrowth = 0;

        // Select the correct rank and growth values based on rankType
        switch(rankType) {
            case "Sword":
                rankStat = SwordRank;
                rankGrowth = SwordGrowth;
                break;
            case "Lance":
                rankStat = SpearRank;
                rankGrowth = LanceGrowth;
                break;
            case "Axe":
                rankStat = AxeRank;
                rankGrowth = AxeGrowth;
                break;
            case "Bow":
                rankStat = BowRank;
                rankGrowth = BowGrowth;
                break;
            case "Dagger":
                rankStat = DaggerRank;
                rankGrowth = DaggerGrowth;
                break;
            case "Fire":
                rankStat = FireRank;
                rankGrowth = FireGrowth;
                break;
            case "Water":
                rankStat = WaterRank;
                rankGrowth = WaterGrowth;
                break;
            case "Light":
                rankStat = LightRank;
                rankGrowth = LightGrowth;
                break;
            case "Dark":
                rankStat = DarkRank;
                rankGrowth = DarkGrowth;
                break;
            case "Fist":
                rankStat = FistRank;
                rankGrowth = FistGrowth;
                break;
            default:
                Debug.LogError("Invalid rank type specified: " + rankType);
                return;
        }

        // Calculate secured points and any additional increase
        int securedPoints = 0;
        int remainingPoints = rankGrowth;

        while (remainingPoints > 100) {
            remainingPoints -= 100;
            securedPoints += 1;
        }

        int statRoller = Random.Range(0, 100);
        if (unitStats.cheatRank > 0 || statRoller < remainingPoints) {
            rankStat += 1;
            if (unitStats.cheatRank > 0) {
                unitStats.cheatRank -= 1;
            }
        }

        rankStat += securedPoints;
        unitStats.rankPoints -= 1;

        // Update the relevant rank variable after modification
        switch(rankType) {
            case "Sword": SwordRank = rankStat; break;
            case "Lance": SpearRank = rankStat; break;
            case "Axe": AxeRank = rankStat; break;
            case "Bow": BowRank = rankStat; break;
            case "Dagger": DaggerRank = rankStat; break;
            case "Fire": FireRank = rankStat; break;
            case "Water": WaterRank = rankStat; break;
            case "Light": LightRank = rankStat; break;
            case "Dark": DarkRank = rankStat; break;
            case "Fist": FistRank = rankStat; break;
        }
    }

    public void AddScroll(string growthType){
        switch(growthType){
            case "HP":
                scrolls.Add("HP");
                HPGrowth += 50;
                break;
            case "MP":
                scrolls.Add("MP");
                MPGrowth += 30;
                break;

            case "STR":
                scrolls.Add("STR");
                STRGrowth += 10;
                break;

            case "DEF":
                scrolls.Add("DEF");
                DEFGrowth += 10;
                break;

            case "INT":
                scrolls.Add("INT");
                INTGrowth += 10;
                break;

            case "SPR":
                scrolls.Add("SPR");
                SPRGrowth += 10;
                break;

            case "AGI":
                scrolls.Add("AGI");
                AGIGrowth += 10;
                break;

            case "Sword":
                scrolls.Add("Sword");
                SwordGrowth += 10;
                break;

            case "Lance":
                scrolls.Add("Lance");
                LanceGrowth += 10;
                break;

            case "Axe":
                scrolls.Add("Axe");
                AxeGrowth += 10;
                break;

            case "Dagger":
                scrolls.Add("Dagger");
                DaggerGrowth += 10;
                break;

            case "Bow":
                scrolls.Add("Bow");
                BowGrowth += 10;
                break;

            case "Fire":
                scrolls.Add("Fire");
                FireGrowth += 10;
                break;

            case "Water":
                scrolls.Add("Water");
                WaterGrowth += 10;
                break;

            case "Light":
                scrolls.Add("Light");
                LightGrowth += 10;
                break;

            case "Dark":
                scrolls.Add("Dark");
                DarkGrowth += 10;
                break;

            case "Fist":
                scrolls.Add("Fist");
                FistGrowth += 10;
                break;
            default:
                Debug.LogWarning("Unknown growth type: " + growthType);
                break;
        }
    }

    public void RemoveScroll(string growthType)
    {
        switch (growthType)
        {
            case "HP":
                scrolls.Remove("HP");
                HPGrowth -= 50;
                break;

            case "MP":
                scrolls.Remove("MP");
                MPGrowth -= 30;
                break;

            case "STR":
                scrolls.Remove("STR");
                STRGrowth -= 10;
                break;

            case "DEF":
                scrolls.Remove("DEF");
                DEFGrowth -= 10;
                break;

            case "INT":
                scrolls.Remove("INT");
                INTGrowth -= 10;
                break;

            case "SPR":
                scrolls.Remove("SPR");
                SPRGrowth -= 10;
                break;

            case "AGI":
                scrolls.Remove("AGI");
                AGIGrowth -= 10;
                break;

            case "Sword":
                scrolls.Remove("Sword");
                SwordGrowth -= 10;
                break;

            case "Lance":
                scrolls.Remove("Lance");
                LanceGrowth -= 10;
                break;

            case "Axe":
                scrolls.Remove("Axe");
                AxeGrowth -= 10;
                break;

            case "Dagger":
                scrolls.Remove("Dagger");
                DaggerGrowth -= 10;
                break;

            case "Bow":
                scrolls.Remove("Bow");
                BowGrowth -= 10;
                break;

            case "Fire":
                scrolls.Remove("Fire");
                FireGrowth -= 10;
                break;

            case "Water":
                scrolls.Remove("Water");
                WaterGrowth -= 10;
                break;

            case "Light":
                scrolls.Remove("Light");
                LightGrowth -= 10;
                break;

            case "Dark":
                scrolls.Remove("Dark");
                DarkGrowth -= 10;
                break;

            case "Fist":
                scrolls.Remove("Fist");
                FistGrowth -= 10;
                break;

            default:
                Debug.LogWarning("Unknown growth type: " + growthType);
                break;
        }
    }
}
