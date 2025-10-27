using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractingUnits : MonoBehaviour
{
    public TMP_Text recentDamage;
    public GameObject recentAttacker;
    public GameObject unitPanel;
    public int unitSide;
    public int damageAmount;
    public bool damageFlag;
    private bool stateChecker;
    public StateTurnMachine stateTurnMachine;
    
    // Start is called before the first frame update
    void Awake()
    {
        stateChecker = true;    
        
          
        
    }

    // Update is called once per frame
    void Update()
    {
        /*if(stateChecker){
            stateTurnMachine = FindObjectOfType<StateTurnMachine>();
            if(stateTurnMachine != null){
                Debug.Log("LOLOLOLOL");
                if(unitSide == 0){
                    stateTurnMachine.addSelf(gameObject, ref unitPanel, true);
                }
                else if(unitSide == 1){
                    stateTurnMachine.addSelf(gameObject, ref unitPanel, false);
                }
            }
            stateChecker = false;
        }*/
        
        if(damageFlag == true){
            //Debug.Log($"Damage Recorded: {damageAmount}");
            ApplyBonusEffects(this.gameObject, recentAttacker, damageAmount);
            damageFlag = false;
        }
    }

    public void takeDamage(int damageDealt, GameObject source){
        damageAmount = damageDealt;
        recentAttacker = source; 
        damageFlag = true;
        Debug.Log("THE AREEEEE");
        updateStats(source);
        
    }
    public void UpdateUnitPanel(GameObject panelChoice){
        unitPanel = panelChoice;
    }
    public void updateStats(GameObject source){
        DisplayUnitStats displayer = unitPanel.GetComponentInChildren<DisplayUnitStats>();
        UnitStats uniter = this.gameObject.GetComponent<UnitStats>();
        PassiveManager PassiveManager = this.gameObject.GetComponent<PassiveManager>();
        List<PassiveEffects> sourcePassives = new List<PassiveEffects>();
        if (PassiveManager != null)
        {
            
            foreach (GameObject go in PassiveManager.unitPassives)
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

        foreach (PassiveEffects targetPassive in sourcePassives)
        {
            if(targetPassive.passiveProc.Contains("updatingStats")){
                targetPassive.ApplyEffect(this.gameObject, this.gameObject);
            }
          
            
        }
        uniter.HPDamageCheck();
        uniter.DisplayUpdate(displayer);
    }

    private void ApplyBonusEffects(GameObject source, GameObject target, int skillDamage)
    {
        // Get all BonusEffect components attached to the skill GameObject
        DamagedEffects[] bonusEffects = GetComponents<DamagedEffects>();

        // Apply each bonus effect
        foreach (DamagedEffects bonusEffect in bonusEffects)
        {
            bonusEffect.InflictEffect(source, target, skillDamage);
        }
    }
}
