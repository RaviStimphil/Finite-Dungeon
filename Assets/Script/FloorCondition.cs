using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FloorCondition : MonoBehaviour
{
    public TMP_Text messageText;

    public List<string> messages;

    public Button choiceButton1;
    public Button choiceButton2;

    public List<string> outcomes;

    public int counter;

    

    // Start is called before the first frame update
    void Start()
    {
        messageText.text = messages[0];

        choiceButton1.onClick.AddListener(ChooseNext);
        //choiceButton2.onClick.AddListener(ChooseThird);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ChooseNext()
    {
        if(counter == 0){

        }
        if(counter < messages.Count){
            counter++;
        }
        messageText.text = messages[counter];
    }

    
}
