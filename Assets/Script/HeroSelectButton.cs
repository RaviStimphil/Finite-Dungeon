using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class HeroSelectButton : MonoBehaviour
{
    public GameObject heroData;
    public GameObject statusPanel;
    
    
    // Start is called before the first frame update
    void Start()
    {
        //statusPanel = GameObject.Find("HeroSelectPanel");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DisplayStatPanel(){
        statusPanel.GetComponent<HeroSelectPanel>().UpdateStatDisplay(heroData);
    }

    

}
