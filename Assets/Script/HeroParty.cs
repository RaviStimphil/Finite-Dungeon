using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class HeroParty : MonoBehaviour
{
    public List<GameObject> heroParty;
    public TMP_Text addPartyText;
    public GameObject heroSelectionPanel;
    public GameObject heroPrefab;
    public GameObject partyControllerPrefab;
    public int maxPartyCount = 4;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        AddOrRemove(heroSelectionPanel);
    }

    public void ChangeParty(GameObject heroChoiceSource){
        GameObject heroChoice = heroChoiceSource.GetComponent<HeroSelectPanel>().heroSource;
        if(heroParty.Contains(heroChoice)){
            RemoveFromParty(heroChoice);
        }
        else{
            if(heroParty.Count >= maxPartyCount){
                
            }
            else{
                AddToParty(heroChoice);
            }
            
        }
    }

    public void AddOrRemove(GameObject heroChoiceSource){
        GameObject heroChoice = heroChoiceSource.GetComponent<HeroSelectPanel>().heroSource;
        
        
        if(heroParty.Contains(heroChoice)){
            addPartyText.text = "Remove from Party";
        }
        else{
            if(heroParty.Count >= maxPartyCount){
                addPartyText.text = "Party is Full";
            }
            else{
                addPartyText.text = "Add to Party";
            }
        }
        
        
    }

    public void AddToParty(GameObject heroChoice){ 
        heroParty.Add(heroChoice);

    }
    public void RemoveFromParty(GameObject heroChoice){
        heroParty.Remove(heroChoice);
    }

    public void changeParty()
    {
        // Instantiate or find the PartyController
        GameObject partyControllerObj = GameObject.FindObjectOfType<PartyController>()?.gameObject;

        if (partyControllerObj == null)
        {
            // If no PartyController exists, instantiate it
            partyControllerObj = Instantiate(partyControllerPrefab); // Ensure that you have a prefab reference to PartyController
            DontDestroyOnLoad(partyControllerObj); // Make sure PartyController isn't destroyed on scene load
        }

        PartyController partyController = partyControllerObj.GetComponent<PartyController>();

        // Clear current hero list in PartyController
        partyController.heroList.Clear();

        // Loop through the heroParty and instantiate clones
        foreach (GameObject hero in heroParty)
        {
            GameObject heroClone = Instantiate(heroPrefab);
            BaseHero baseHeroism = heroClone.GetComponent<BaseHero>();

            baseHeroism.uniqueCharacter = hero;

            // Set the heroClone as a child of PartyController
            heroClone.transform.SetParent(partyController.transform);

            // Add the heroClone to the PartyController's heroList
            partyController.heroList.Add(heroClone);

            // Prevent the heroClone from being destroyed on load
            DontDestroyOnLoad(heroClone);
        }

        // Load the next scene
        SceneManager.LoadScene(2);
    }
}
