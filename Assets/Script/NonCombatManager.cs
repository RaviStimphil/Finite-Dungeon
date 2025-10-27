using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NonCombatManager : MonoBehaviour
{
    //Need to make four buttons that correpond to heroes in party.
    //An List of floors that can be changed easily per run. 
    //Each floor has as data for stuff. 
    //The buttons for the units call up their data.
    //I need to make a panel for unit choices and such. Like for example, Floor 11.
    //A common panel will be chest and money and scrolls. 
    //All the common panels will be called up when the data commands it.
    //
    public List<GameObject> units = new List<GameObject>();
    public GameObject unitPanel;
    public GameObject unitButtonPrefab;
    public int currentFloor; 
    //I'm going to make panel for each of the screen. I need to look at Chat GPT code.
    
    public enum GameState
    {
        eventState,
        shopState,
        unitDisplayState
    }
    private Dictionary<GameState, GameObject> statePanels;

    public GameObject eventPanel;
    public GameObject shopPanel;
    public GameObject unitDisplayPanel;
    public GameState currentState;
    
    public Level firstThing = new Level(Level.LevelType.Event);
    // Start is called before the first frame update
    void Start()
    {
        statePanels = new Dictionary<GameState, GameObject>
        {
            { GameState.eventState, eventPanel },
            { GameState.shopState, shopPanel },
            { GameState.unitDisplayState, unitDisplayPanel }
        };

        // Set the initial state
        SetState(GameState.eventState);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetState(GameState newState)
    {
        // Deactivate all panels
        foreach (var panel in statePanels.Values)
        {
            panel.SetActive(false);
        }

        // Set the new state
        currentState = newState;

        // Activate the panel corresponding to the new state
        if (statePanels.ContainsKey(currentState))
        {
            statePanels[currentState].SetActive(true);
        }
    }

    /*public void addSelf(GameObject entity, ref GameObject panel){
        units.Add(entity);
        
        GameObject unitPanelling = Instantiate(unitPrefab, scrollViewAlly);
        if(unitPanelling.TryGetComponent<UnitPanel>(out UnitPanel item)){
            item.ChangeUnit(entity);                
        }
        allyUnits.Add(entity);
        panel = unitPanelling;
        entity.GetComponent<InteractingUnits>().UpdateUnitPanel(unitPanelling);

        
    }*/

    public void PanelChange(int choice){
        switch(choice){
            case 0:
                SetState(GameState.eventState);
                break;
            case 1:
                SetState(GameState.shopState);
                break;
            case 2:
                SetState(GameState.unitDisplayState);
                break;
        }

    }

    public void UpdateLevel(){

    }

    public void UpdateUnits(List<GameObject> heroParty){
        units.Clear();
        for(int i = 0; i < heroParty.Count; i++){
            units.Add(heroParty[i]);
        }
    }

    public void UpgradeUnit(GameObject hero/*, string statType, int amount*/){
        string statType = "EXP";
        int amount = 40;
        UnitStats statOrigin = hero.GetComponent<UnitStats>();
        BaseHero statBegin = hero.GetComponent<BaseHero>();
        switch(statType){
            case "EXP":
                statBegin.GainEXP(amount);
                break;
        }
    }

    public void UpgradeAll(/*string statType, int amount*/){
        string statType = "EXP";
        int amount = 40;
        for(int i = 0; i < units.Count; i++){
            UpgradeUnit(units[i]);
        }
    }

    public void UpdateUnitPanel(){
        foreach (Transform child in unitPanel.transform)
        {
            Destroy(child.gameObject);
        }
        foreach(GameObject unit in units){
            GameObject heroButton = Instantiate(unitButtonPrefab);
            UnitButton unitButton = heroButton.GetComponent<UnitButton>();

            unitButton.originUnit = unit;
            heroButton.GetComponent<Button>().onClick.AddListener(() => DisplayPanelActive(unitButton.originUnit));
            heroButton.transform.SetParent(unitPanel.transform, false);

        }
    }

    public void SetAllUnActive(){
        eventPanel.SetActive(false);
        shopPanel.SetActive(false);
        unitDisplayPanel.SetActive(false);
    }

    public void DisplayPanelActive(GameObject thingy){
        SetAllUnActive();
        unitDisplayPanel.GetComponent<DisplayHeroStats>().currentCharacter = thingy; 
        unitDisplayPanel.SetActive(true);
    }

    
    //I might skip this because. 
    /*public void HoverUpdate()
    {
        if (starter && skiller != null && originSkill != null)
        {
            skiller.skillObject = originSkill;  
        }
    }*/
}
