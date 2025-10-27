using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetButtonBattle : MonoBehaviour
{
    public GameObject parentTarget;
    public string activeState;
    public StateTurnMachine stateMachine;

    void Start(){
        stateMachine = FindObjectOfType<StateTurnMachine>();
    }
    
    void Update(){

    }
    
}
