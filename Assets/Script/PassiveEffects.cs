using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveEffects : MonoBehaviour
{
    public float[] numbers;
    public string[] terms; 
    public string passiveName;
    public int passiveId;
    public bool passiveActive; 

    /*public enum PassiveTiming{
        takingDamage,
        dealingDamage, //Figure out how to make it so I can ignore defense.
        afterPurging,
        turnStart,
        turnEnd,
        cycleStart,
        cycleEnd,
        onDefeat,
        onKill,
        whenSolo,
        takingHeal,
        dealingHeal,
        targettingChange,
        belowHP,
        aboveHP,
        afterActing,
        afterAttack,
        

    }*/
    public List<string> passiveProc;
    public int? useAmount = null;

   
    public void ApplyEffect(GameObject source, GameObject target){   
        Debug.Log("I have a passive, do you?");
       // Debug.Log(source.name + " " + target.name);
        /*System.Action<GameObject, GameObject> doubleDamageEffect = (src, trg) =>
        {
            UnitStats targetStats = target.GetComponent<UnitStats>();
            targetStats.HPCurrent = 0;
        };
        doubleDamageEffect(source, target);*/
        /*System.Action<GameObject> doubleDamageEffect = (src) =>
        {
            UnitStats sourceStats = source.GetComponent<UnitStats>();
            if(sourceStats.HPCurrent < sourceStats.HPClone){
                sourceStats.HPCurrent = 0;
            }
            
        };*/
        switch(passiveId){
            case 1:
                System.Action<GameObject, GameObject> doubleDamageEffect1 = (src, trg) =>
                {
                    useAmount ??= 1;
                    if(useAmount > 0){
                        UnitStats targetStats = target.GetComponent<UnitStats>();
                        targetStats.HPCurrent = 0;
                        useAmount--;
                    }
                    
                };
                doubleDamageEffect1(source,target);
                break;
            case 2:
                System.Action<GameObject, GameObject> doubleDamageEffect2 = (src, trg) =>
                {
                    useAmount ??= 4;
                    if(useAmount > 0){
                        UnitStats sourceStats = source.GetComponent<UnitStats>();
                        sourceStats.HPCurrent += 5;
                        Debug.Log(source.name + " " + target.name);
                        useAmount--;
                    }
                    
                };
                doubleDamageEffect2(source,target);
                break;
            case 3:
                System.Action<GameObject> doubleDamageEffect3 = (src) =>
                {
                    UnitStats sourceStats = source.GetComponent<UnitStats>();
                    if(sourceStats.HPCurrent < 25 && !sourceStats.buffIds.Contains("INTBuff")){
                        
                        sourceStats.INTClone += 30;
                        sourceStats.buffIds.Add("INTBuff");
                    }
                    if(!(sourceStats.HPCurrent < 25) && sourceStats.buffIds.Contains("INTBuff")){
                        sourceStats.INTClone -= 30;
                        sourceStats.buffIds.Remove("INTBuff");
                    }
                    
                };
                doubleDamageEffect3(source);
                break;
            case 4:
                System.Action<GameObject> doubleDamageEffect4 = (src) =>
                {
                    UnitStats sourceStats = source.GetComponent<UnitStats>();
                    sourceStats.DEFClone += 2;
                    
                    
                };
                doubleDamageEffect4(source);
                break;
            default:
                break;
        }
        
        
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
