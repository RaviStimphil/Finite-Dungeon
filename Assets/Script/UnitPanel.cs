using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitPanel : MonoBehaviour
{
    public GameObject unitSource;
    public GameObject displayUnitStats;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (unitSource != null && !displayUnitStats.gameObject.activeSelf)
        {
            // Activate the DisplayUnitStats component
           
            displayUnitStats.GetComponent<DisplayUnitStats>().unitSource = unitSource;
            displayUnitStats.SetActive(true);
        }
    }
    

    public void addTargetMachine(){
        StateTurnMachine stateMachine = FindObjectOfType<StateTurnMachine>();
        stateMachine.targetingSkill(unitSource);

    }

    public void addSourceMachine(){
        StateTurnMachine stateMachine = FindObjectOfType<StateTurnMachine>();
        stateMachine.selectingUnit(unitSource);

    }
    public void ChangeUnit(GameObject unit){
        unitSource = unit;
    }
}
