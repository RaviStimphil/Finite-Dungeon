using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DisplayUnitStats : MonoBehaviour
{
    public UnitPanel unitPanel; 
    public GameObject unitSource;

    public TMP_Text HPText;
    public TMP_Text MPText;
    public TMP_Text STRText;
    public TMP_Text DEFText;
    public TMP_Text INTText;
    public TMP_Text SPRText;
    public TMP_Text AGIText;
    // Start is called before the first frame update
    
    void OnEnable()
    {
        unitSource = unitPanel.unitSource;
        Debug.Log("I have been summoned: " + unitSource.name);
        UnitStats baseHero = unitSource.GetComponent<UnitStats>();

        // Update the TMP_Text components with the stat values
        HPText.text = baseHero.HPCurrent.ToString();
        MPText.text = baseHero.MPStat.ToString();
        STRText.text = baseHero.STRStat.ToString();
        DEFText.text = baseHero.DEFStat.ToString();
        INTText.text = baseHero.INTStat.ToString();
        SPRText.text = baseHero.SPRStat.ToString();
        AGIText.text = baseHero.AGIStat.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateDisplay(GameObject unitSource){

    }


}
