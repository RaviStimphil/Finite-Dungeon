using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DisplayEnemyStats : MonoBehaviour
{
    public TMP_Text HPText;
    public TMP_Text STRText;
    public TMP_Text DEFText;
    public TMP_Text SPRText;
    public TMP_Text AGIText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UnitStats baseHero = this.gameObject.GetComponent<UnitStats>();

        // Update the TMP_Text components with the stat values
        HPText.text = baseHero.HPCurrent.ToString();
        STRText.text = baseHero.STRStat.ToString();
        DEFText.text = baseHero.DEFStat.ToString();
        SPRText.text = baseHero.SPRStat.ToString();
        AGIText.text = baseHero.AGIStat.ToString();
    }
}
