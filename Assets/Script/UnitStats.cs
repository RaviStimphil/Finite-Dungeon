using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitStats : MonoBehaviour
{
    public int level = 1;
    public int EXP = 0;
    public int rankPoints = 0;
    public int cheatRank = 0;
    
    public int HPStat = 25;
    public int HPCurrent = 25;
    public int MPStat = 15;
    public int MPCurrent = 15;
    public int STRStat = 5;
    public int DEFStat = 5;
    public int INTStat = 5;
    public int SPRStat = 5;
    public int AGIStat = 5;

    public int HPClone = 25;
    public int MPClone = 15;
    public int STRClone = 5;
    public int DEFClone = 5;
    public int INTClone = 5;
    public int SPRClone = 5;
    public int AGIClone = 5;

    public int regen;
    public int priority;

    public float damageOutputMultipler = 1;
    public float damageInputMultipler = 1;
    public int damageOutputAddition = 0;
    public int damageInputAddition = 0;
    public int damageThreshold = 0; 
    public float healInputMultipler = 1;
    public float healOutputMultipler = 1;
    public int minimumCurrentHP = 0;


    public string equippedWeapon;
    public string damageWeapon;
    public int basicBonusDamage;

    public List<string> weaponWeaknesses;

    public int placement;
    public int aggroPoints;
    public bool active;
    public bool siding;
    public int stunPoints;
    public int actionPoints = 1; 

    public List<string> buffIds;

    

    public bool isDead;

    //Passive bonus damage, defense ignore, 
    
    // Start is called before the first frame update
    void Start()
    {
        StatReset();
        HPCurrent = HPClone;
        MPCurrent = MPClone;
        priority = AGIStat;
        
    }

    // Update is called once per frame
    void Update()
    {
        StatCap(HPCurrent, HPClone);
        StatCap(MPCurrent, MPClone);
        StatCap(HPClone, 9999);
        StatCap(MPClone, 9999);
        StatCap(STRClone, 999);
        StatCap(DEFClone, 999);
        StatCap(INTClone, 999);
        StatCap(SPRClone, 999);
        StatCap(AGIClone, 999);
        StatCap(regen, 999);

    }

    public void StatReset(){
        STRClone = STRStat;
        DEFClone = DEFStat;
        INTClone = INTStat;
        SPRClone = SPRStat;
        AGIClone = AGIStat;
        MPClone = MPStat;
        HPClone = HPStat;
        
    }
    public void PurgingEffect(){
        regen = (int) Mathf.Floor(regen/2);
        StatReset();
        Debug.Log("WE HAVE BEEN PURGED");
        //All the passives that trigger during this time. 
    }

    public void StatCap(int statNum, int statMax){
        if(statNum > statMax){
            statNum = statMax;
        }

    }

    
    public void HPDamageCheck(){
        if(HPCurrent < minimumCurrentHP){
            HPCurrent = minimumCurrentHP;
        }
        if(HPCurrent > HPClone){
            HPCurrent = HPClone;
        }

        if(HPCurrent <= 0){
            isDead = true;
        }

    }

    public void DisplayUpdate(DisplayUnitStats panel){
        

        panel.HPText.text = HPCurrent.ToString();
        panel.MPText.text = MPCurrent.ToString();
        panel.STRText.text = STRClone.ToString();
        panel.DEFText.text = DEFClone.ToString();
        panel.INTText.text = INTClone.ToString();
        panel.SPRText.text = SPRClone.ToString();
        panel.AGIText.text = AGIClone.ToString();
    }

    public void IncreasePriority(int priorityBuff){
        priority += priorityBuff;
    }

}
