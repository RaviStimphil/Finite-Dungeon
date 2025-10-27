using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StateTurnMachine : MonoBehaviour
{
    public string stateGame;
    public int teller;
    public int bestOne;
    public bool allActed;
    public int numPlayers;
    public bool battleStart;
    public List<GameObject> units = new List<GameObject>();
    public List<GameObject> allyUnits = new List<GameObject>();
    public List<GameObject> enemyUnits = new List<GameObject>();
    public List<GameObject> activeUnits = new List<GameObject>();
    public GameObject selectedSkill;
    public GameObject selectedSkillSource;
    public List<GameObject> selectedSkillTarget;
    public int turnCount; 

    public Transform scrollViewAlly;
    public Transform scrollViewEnemy;
    public GameObject unitPrefab;

    public GameObject battleMenu;

    public GameObject unitPanel;
    public GameObject allEnemyButton;
    public GameObject allAllyButton;
    public GameObject allUnitButton;
    public GameObject randomEnemyButton;
    public GameObject randomAllyButton;

    public GameObject elementPanel;
    

    void Start(){
        BattleBegin();
    }
    void Update(){
        
        if(activeUnits.Count < 1){
            AllActiveUnits();
        }
        
        
        if(allActed == true){
            Debug.Log(allActed);
            //End of turn effects proc. 
            for(int i = 0; i < units.Count; i++){
                Debug.Log("EVERYEPENEE");
                units[i].GetComponent<UnitStats>().actionPoints = 1;
                
            }
            allActed = false;
            //Debug.Log("YYYY");
            turnCount++;

            if(turnCount > 0 && turnCount % 5 == 0){
                foreach (GameObject unit in units)
                {
                    UnitStats unitStats = unit.GetComponent<UnitStats>();
                    InteractingUnits interactUnits = unit.GetComponent<InteractingUnits>();
                    if (unitStats != null)
                    {
                        unitStats.PurgingEffect();
                        interactUnits.updateStats(unit);
                    }
                }
            }
            //Start of turn effects

        }
    }

    public void BattleBegin(){
        if(units.Count == 0){
            InteractingUnits[] interacters = FindObjectsOfType<InteractingUnits>();
            foreach(InteractingUnits unit in interacters){
                if(unit.unitSide == 0){
                    addSelf(unit.gameObject, ref unitPanel, true);
                    
                }
                if(unit.unitSide == 1){
                    addSelf(unit.gameObject, ref unitPanel, false);
                }
                
            }

        }
    }
     
    public void afterSkillUse(GameObject entity, bool isPlayer){
        
       if (entity.GetComponent<UnitStats>().actionPoints <= 0){
            activeUnits.RemoveAt(0);
            if(isPlayer){
                InteractingUnits interactingUnit = entity.GetComponent<InteractingUnits>();
                if (interactingUnit != null && interactingUnit.unitPanel != null)
                {
                    UnitPanel unitPanel = interactingUnit.unitPanel.GetComponent<UnitPanel>();
                    if (unitPanel != null)
                    {
                        Transform selectButton = unitPanel.transform.Find("SelectButton");
                        if (selectButton != null)
                        {
                            //Debug.Log("Is it going off?");
                            selectButton.gameObject.SetActive(false);
                        }
                    }
                }
            }
            // Deactivate the select button of the unit
            
        }
        
        
    }
    public void AllActiveUnits()
    {
        int firstUnit = HighestUnit(units);
        if (firstUnit != -1){
            bool playerSide = units[firstUnit].GetComponent<UnitStats>().siding == false;
            units[firstUnit].GetComponent<UnitStats>().active = true;
            activeUnits.Add(units[firstUnit]);

            while (true)
            {
                int nextUnitIndex = HighestUnit(units);
                if (nextUnitIndex == -1 || units[firstUnit].GetComponent<UnitStats>().siding != units[nextUnitIndex].GetComponent<UnitStats>().siding)
                {
                    // If there are no more units or the next unit has a different side, exit the loop
                    break;
                }

                // Add the next unit to active units and mark it as active
                activeUnits.Add(units[nextUnitIndex]);
                units[nextUnitIndex].GetComponent<UnitStats>().active = true;
            }

            // Call the appropriate acting method based on the side of the first unit
            if (playerSide)
            {
                playerActing();
            }
            else
            {
                enemyActing();
            }
        }
        else{
            allActed = true;
        }
    }
    public int HighestUnit(List<GameObject> entity){
        int unitScore = 0;
        int k = -1;
        for(int i = 0; i < units.Count; i++){
            
            if(units[i].GetComponent<UnitStats>().priority > unitScore &&  units[i].GetComponent<UnitStats>().actionPoints > 0 && units[i].GetComponent<UnitStats>().active == false){
                
                unitScore = units[i].GetComponent<UnitStats>().priority;
                k = i;
            }
        }
        Debug.Log(k);
        return k;
        
    }
    public void addSelf(GameObject entity, ref GameObject panel, bool allyUnit){
        units.Add(entity);
        if(allyUnit){
            GameObject unitPanelling = Instantiate(unitPrefab, scrollViewAlly);
            if(unitPanelling.TryGetComponent<UnitPanel>(out UnitPanel item)){
                item.ChangeUnit(entity);                
            }
            allyUnits.Add(entity);
            panel = unitPanelling;
            entity.GetComponent<InteractingUnits>().UpdateUnitPanel(unitPanelling);

        }
        else{
            GameObject unitPanelling = Instantiate(unitPrefab, scrollViewEnemy);
            if(unitPanelling.TryGetComponent<UnitPanel>(out UnitPanel item)){
                item.ChangeUnit(entity);                
            }
            enemyUnits.Add(entity);
            panel = unitPanelling;
            entity.GetComponent<InteractingUnits>().UpdateUnitPanel(unitPanelling);
        }
               
    }
    public void removeSelf(GameObject entity){
        units.Remove(entity);
    }

    public string StateCheck(){
        return stateGame;
    }
    public void playerActing(){
        foreach(GameObject allyUnit in allyUnits){
            if(allyUnit.GetComponent<UnitStats>().active == true && allyUnit.GetComponent<UnitStats>().actionPoints > 0){
                
                InteractingUnits interactingUnit = allyUnit.GetComponent<InteractingUnits>();
                if(interactingUnit != null && interactingUnit.unitPanel != null)
                {
                    UnitPanel unitPanel = interactingUnit.unitPanel.GetComponent<UnitPanel>();
                    if(unitPanel != null)
                    {
                        // Activate the target button child of the unit panel
                        Transform selectButton = unitPanel.transform.Find("SelectButton");
                        if(selectButton != null)
                        {
                            selectButton.gameObject.SetActive(true);
                        }
                    }
                }
            }
            int i = 0;
            while(selectedSkillSource == null && i < allyUnits.Count){
            
                if(allyUnits[i].GetComponent<UnitStats>().active == true){
                    selectingUnit(allyUnits[i]);
                    
                }
                else{
                   
                }
                i++;
            }
            
        }
        
        
    }
    //Use this for default source stuff. 
    public void selectingUnit(GameObject source){
        selectedSkillSource = source;
        battleMenu.GetComponent<SkillMenuBattle>().SelectHero(source);
        stateGame = "PlayerChoosing";
    }
    public void cancelSelectingUnit(GameObject source){
        cancelSelectedSkill();
        selectedSkillSource = null;
        battleMenu.GetComponent<SkillMenuBattle>().SelectHero(null);
        stateGame = "PlayerTurn";
    }
    public void selectingSkill(GameObject skillAdded){
        
        selectedSkill = skillAdded;
        SkillData skillStuff = skillAdded.GetComponent<SkillData>();
        switch(skillStuff.beforeTarget){
            case "ElementSwitch":
                stateGame = "PlayerSkillTargeting";
                elementPanel.gameObject.SetActive(true);
                break;
            default:
                stateGame = "PlayerSkillTargeting";
                activeTargetButton(selectedSkill.GetComponent<SkillData>().targetType);
                break;
        }
        
    }
    //Where the weird things go
    public void SelectingElement(string element){
        SkillData skillStuffn = selectedSkill.GetComponent<SkillData>();
        skillStuffn.beforeTargetInfo = element;
        CancelSelectingUI();
        stateGame = "PlayerSkillTargeting";
        activeTargetButton(selectedSkill.GetComponent<SkillData>().targetType);
    }
    public void CancelSelectingUI(){
        elementPanel.gameObject.SetActive(false);
    }
    public void cancelSelectedSkill(){
        
        selectedSkill = null;
        stateGame = "PlayerSkillChoosing";
        deactiveTargetButton();
    }

    public void targetingSkill(GameObject target){
        selectedSkillTarget.Add(target);
        stateGame = "PlayerSkillExecute";
        playerSkillExecution();
    }

    public void targetAllEnemies(string choice){

        switch(choice){
            case "Enemy":
                for(int i = 0; i < enemyUnits.Count; i++){
                    selectedSkillTarget.Add(enemyUnits[i]);
                }
                break;
            case "Ally":
                for(int i = 0; i < allyUnits.Count; i++){
                    selectedSkillTarget.Add(allyUnits[i]);
                }
                break;
            case "Both":
                for(int i = 0; i < allyUnits.Count; i++){
                    selectedSkillTarget.Add(allyUnits[i]);
                }
                for(int i = 0; i < enemyUnits.Count; i++){
                    selectedSkillTarget.Add(enemyUnits[i]);
                }
                break;
            default:

                break;
        }
        
        stateGame = "PlayerSkillExecute";
        playerSkillExecution();
        
    }

    public void targetRandomEnemies(){
        int amount = selectedSkill.GetComponent<SkillData>().randomTargetAmount;
        
        for(int i = 0; i < enemyUnits.Count; i++){
            int randomNumber = UnityEngine.Random.Range(0, enemyUnits.Count);
            selectedSkillTarget.Add(enemyUnits[randomNumber]);
        }
        stateGame = "PlayerSkillExecute";
        playerSkillExecution();
        
    }

    public void activeTargetButton(string targetting){
        switch(targetting){
            case "SingleEnemy":
                ActivateTargetButtons(enemyUnits);
                break;
            case "AllEnemy":
                allEnemyButton.gameObject.SetActive(true);
                break;
            case "RandomEnemy":
                randomEnemyButton.gameObject.SetActive(true);
                break;
            case "SingleAlly":
                ActivateTargetButtons(allyUnits);
                //Get buttons for allies;
                break;
            case "AllyButUser":
                //Get buttons for allies excluding user.
                break;
            case "AllAlly":
                allAllyButton.gameObject.SetActive(true);
                break;
            case "RandomAlly":
                //Get the button for random allies.
                break;
            case "AllyOrEnemy":
                //Get everyone's button.
                break;
            case "AllEnemiesAndAllies":
                allUnitButton.gameObject.SetActive(true);
                //Get the button that gets everyone.
                break;
            case "EnemyAndLowestAlly":
                grabTarget("LowestHPAlly");
                ActivateTargetButtons(enemyUnits);
                //Do what Single Enemy does but add the lowest HP ally as well.
                break;
            case "User":
                //Get only the user.
                break;
            default:
                //Get the single enemy.
                break;
            
        }
    }
    private void ActivateTargetButtons(List<GameObject> units)
    {
        foreach(GameObject unit in units)
        {
            InteractingUnits interactingUnit = unit.GetComponent<InteractingUnits>();
            if(interactingUnit != null && interactingUnit.unitPanel != null)
            {
                UnitPanel unitPanel = interactingUnit.unitPanel.GetComponent<UnitPanel>();
                if(unitPanel != null)
                {
                    Transform targetButton = unitPanel.transform.Find("TargetButton");
                    if(targetButton != null)
                    {
                        targetButton.gameObject.SetActive(true);
                    }
                }
            }
        }
    }

    public void grabTarget(string choice){
        switch(choice){
            case "LowestHPAlly":
                int j = 0;
                float lowestPercent = 1f;
                for(int i = 0; i < allyUnits.Count; i++){
                    float percent = (float) allyUnits[i].GetComponent<UnitStats>().HPCurrent / allyUnits[i].GetComponent<UnitStats>().HPClone;
                    if(percent < lowestPercent){
                        lowestPercent = percent;
                        j = i;
                    }
                }
                break;
        }
        
    }

    public void playerSkillExecution(){
        //Debug.Log("HIII");
        selectedSkill.GetComponent<SkillData>().skillCost(selectedSkillSource, selectedSkillTarget[0]);
        for(int i = 0; i < selectedSkillTarget.Count; i++){
            //Debug.Log("In the i loop");
            for(int j = 0; j < selectedSkill.GetComponent<SkillData>().additionalTargetAmount; j++){
                //Debug.Log("In the j loop");
                selectedSkill.GetComponent<SkillData>().skillExecuted(selectedSkillSource, selectedSkillTarget[i]);

            }
        }
        //Debug.Log("Goiing to BLOWW");
        teller++;
        afterSkillUse(selectedSkillSource, true);
        //Debug.Log("The bomb went");
        clearSkillStuff();
        //Debug.Log("THEE Bomb decayed");
        deactiveTargetButton();
        //Debug.Log("FFKFFFe");
        playerActing();
        
    }
    public void deactiveTargetButton(){
        foreach(GameObject unit in units){
            InteractingUnits interactingUnit = unit.GetComponent<InteractingUnits>();
            if(interactingUnit != null && interactingUnit.unitPanel != null)
            {
                UnitPanel unitPanel = interactingUnit.unitPanel.GetComponent<UnitPanel>();
                if(unitPanel != null)
                {
                    // Activate the target button child of the unit panel
                    Transform targetButton = unitPanel.transform.Find("TargetButton");
                    if(targetButton != null)
                    {
                        targetButton.gameObject.SetActive(false);
                    }
                }
            }
        }
        allAllyButton.gameObject.SetActive(false);
        allEnemyButton.gameObject.SetActive(false);
        randomEnemyButton.gameObject.SetActive(false);

    }

    public void deactiveSelectButton(){
        foreach(GameObject unit in units)
                {
                    InteractingUnits interactingUnit = unit.GetComponent<InteractingUnits>();
                    if(interactingUnit != null && interactingUnit.unitPanel != null)
                    {
                        UnitPanel unitPanel = interactingUnit.unitPanel.GetComponent<UnitPanel>();
                        if(unitPanel != null)
                        {
                            // Activate the target button child of the unit panel
                            Transform selectButton = unitPanel.transform.Find("SelectButton");
                            if(selectButton != null)
                            {
                                selectButton.gameObject.SetActive(false);
                            }
                        }
                    }
                }
    }

    public void enemyActing(){
        //Debug.Log(enemyUnits[0].name);
        if(activeUnits.Count > 0){
            addEnemySource(activeUnits[0]);
            addEnemySkill(selectedSkillSource);
            addEnemyTarget(selectedSkill.GetComponent<SkillData>().targetType);
            enemySkillExecution();
        }
        
    }

    public void addEnemySource(GameObject enemyUnit){
        selectedSkillSource = enemyUnit;
    }

    public void addEnemySkill(GameObject enemyUnit){
        GameObject[] enemyList = enemyUnit.GetComponent<BaseEnemy>().skillSet;
        
        selectedSkill = enemyList[(turnCount-1) % 5];
    }

    public void addEnemyTarget(string targetting){
        switch(targetting){
            case "SingleEnemy":
                selectedSkillTarget.Add(randomPick());
                break;
        }
    }
    public void enemySkillExecution(){
        //Debug.Log("HIII");
        selectedSkill.GetComponent<SkillData>().skillCost(selectedSkillSource, selectedSkillTarget[0]);
        for(int i = 0; i < selectedSkillTarget.Count; i++){
            //Debug.Log("In the i loop");
            for(int j = 0; j < selectedSkill.GetComponent<SkillData>().additionalTargetAmount; j++){
                //Debug.Log("In the j loop");
                selectedSkill.GetComponent<SkillData>().skillExecuted(selectedSkillSource, selectedSkillTarget[i]);

            }
        }
        //Debug.Log("Goiing to BLOWW");
        teller++;
        afterSkillUse(selectedSkillSource, false);
        //Debug.Log("The bomb went");
        clearSkillStuff();
        //Debug.Log("THEE Bomb decayed");
        deactiveTargetButton();
        //Debug.Log("FFKFFFe");
        
        enemyActing();
        
    }

    public GameObject randomPick(){
        List<GameObject> potentialTargets = new List<GameObject>();
        foreach(GameObject ally in allyUnits){
            for(int i = 0; i < ally.GetComponent<UnitStats>().aggroPoints; i++){
                potentialTargets.Add(ally);
            }
        }
        int randomNumber = UnityEngine.Random.Range(0, potentialTargets.Count);

        
        return potentialTargets[randomNumber];
    }

    public void clearSkillStuff(){
        selectedSkill = null;
        selectedSkillSource = null;
        selectedSkillTarget.Clear();
    }
    
}
