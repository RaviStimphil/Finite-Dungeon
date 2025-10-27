using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatButtons : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ElementPicking(string element){
        StateTurnMachine stateMachine = FindObjectOfType<StateTurnMachine>();
        stateMachine.SelectingElement(element);
    }
}
