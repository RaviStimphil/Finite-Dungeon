using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeroSelectPanel : MonoBehaviour
{
    public GameObject heroSource;

    public TMP_Text regionNameText;
    public TMP_Text weaponStartText;

    public TMP_Text HPGrowthText;
    public TMP_Text MPGrowthText;
    public TMP_Text STRGrowthText;
    public TMP_Text DEFGrowthText;
    public TMP_Text INTGrowthText;
    public TMP_Text SPRGrowthText;
    public TMP_Text AGIGrowthText;
    public TMP_Text SwordGrowthText;
    public TMP_Text LanceGrowthText;
    public TMP_Text AxeGrowthText;
    public TMP_Text BowGrowthText;
    public TMP_Text DaggerGrowthText;
    public TMP_Text FireGrowthText;
    public TMP_Text WaterGrowthText;
    public TMP_Text LightGrowthText;
    public TMP_Text DarkGrowthText;
    public TMP_Text FistGrowthText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateStatDisplay(GameObject hero){
        heroSource = hero;
        InitialCharacter heroStats = hero.GetComponent<InitialCharacter>();

        regionNameText.text = heroStats.regionName;
        weaponStartText.text = "Weapons: " + heroStats.weaponStart; 
        HPGrowthText.text = "HP: " + heroStats.HPGrowth + "%";
        MPGrowthText.text = "MP: " + heroStats.MPGrowth + "%";
        STRGrowthText.text = "STR: " + heroStats.STRGrowth + "%";
        DEFGrowthText.text = "DEF: " + heroStats.DEFGrowth + "%";
        INTGrowthText.text = "INT: " + heroStats.INTGrowth + "%";
        SPRGrowthText.text = "SPR: " + heroStats.SPRGrowth + "%";
        AGIGrowthText.text = "AGI: " + heroStats.AGIGrowth + "%";
        SwordGrowthText.text = "Sword: " + heroStats.SwordGrowth + "%";
        LanceGrowthText.text = "Lance: " + heroStats.LanceGrowth + "%";
        AxeGrowthText.text = "Axe: " + heroStats.AxeGrowth + "%";
        BowGrowthText.text = "Bow: " + heroStats.BowGrowth + "%";
        DaggerGrowthText.text = "Dagger: " + heroStats.DaggerGrowth + "%";
        FireGrowthText.text = "Fire: " + heroStats.FireGrowth + "%";
        WaterGrowthText.text = "Water: " + heroStats.WaterGrowth + "%";
        LightGrowthText.text = "Light: " + heroStats.LightGrowth + "%";
        DarkGrowthText.text = "Dark: " + heroStats.DarkGrowth + "%";
        FistGrowthText.text = "Fist: " + heroStats.FistGrowth + "%";
    }
}
