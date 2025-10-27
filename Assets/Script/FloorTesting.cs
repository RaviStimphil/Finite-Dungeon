using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
/*
public class FloorTesting : MonoBehaviour
{
    // Start is called before the first frame update
    public TMP_Text textBox;
    public GameObject shopPanel;
    public GameObject eventPanel;
    public GameObject unitDisplayPanel;
    public GameState currentState;
    public Level currentLevel;
    public List<Level> currentOne;
    public Transform shopViewContent;
    public GameObject shopPrefab;
    public int counter;
    public enum GameState
    {
        eventState,
        shopState,
        unitDisplayState
    }
    private Dictionary<GameState, GameObject> statePanels;

    public class Floor{
        List<Level> levels;
        
        public Floor()
        {
            levels = new List<Level>(); // Initialize the list
        }

        public Floor(List<Level> allLevels)
        {
            levels = new List<Level>(allLevels); // Initialize with the provided list
        }

        public List<Level> GetLevels()
        {
            return levels;
        }

        public void AddLevel(Level level)
        {
            levels.Add(level);
        }
    }
    public class Level{

        public string panelType;
        public string text;
        public int idNumber;
        public Func<bool> condition;
        
        public Level(string txt, int id, Func<bool> condition = null){
            text = txt;
            idNumber = id;
            this.condition = condition;
        }
        public virtual bool CanPlay()
        {
            return condition == null || condition();
        }
        public virtual void UpdateLevelUI(Transform viewContent, GameObject prefab)
        {
            
        }
        
    }
    public class ShopLevel : Level{
        public List<string> shopItems;

        public ShopLevel(string text, int id, List<string> shopItems) : base(text, id)
        {
            this.shopItems = shopItems;
            Debug.Log("This is a shop:");
            //PRefab of items making a 
        }
        public override void UpdateLevelUI(Transform shopViewContent, GameObject shopPrefab)
        {
            // Clear the content of the scroll view before populating it with new items
            foreach (Transform child in shopViewContent)
            {
                Destroy(child.gameObject);
            }

            foreach (string shopItem in shopItems)
            {
                GameObject newShopButton = Instantiate(shopPrefab, shopViewContent);
                // Assuming you have some setup for the shop button here
            }
        }
        
    }
    public Level firstOne = new Level("Hello", 1);
    public Level secondOne = new Level("YOU ARE GOER", 3);
    public Level thirdOne = new Level("BYE :)", 6);

    public List<Level> theOnes;

    public Level firstTwo = new Level("Hello WW", 1);
    public Level secondTwo = new Level("YOU AE GOER", 3);
    public Level thirdTwo = new Level("BBYE (:", 6);

    public List<Level> theTwos;
    public Floor oneFloor = new Floor();
    public Floor twoFloor = new Floor();
    public List<Floor> dungeon = new List<Floor>();
    
    void Start()
    {   
        
        Debug.Log(firstOne.text);
        
        //theOnes.Add(firstOne);
        //theOnes.Add(secondOne);
        //theOnes.Add(thirdOne);
        List<string> shopItems = new List<string> { "Sword", "Shield", "Potion" };

        oneFloor.AddLevel(new ShopLevel("Level 1 Text", 1, shopItems));
        oneFloor.AddLevel(new Level("Level 2 Text", 2));
        oneFloor.AddLevel(new Level("Level 3 Text", 3));
        
        twoFloor.AddLevel(new ShopLevel("Level 1 Text Floor 2", 1, shopItems));

        twoFloor.AddLevel(new Level("Level 2 Text Floor 2", 1));
        twoFloor.AddLevel(new Level("Level 3 Text Floor 2", 1));
        
        dungeon.Add(oneFloor);
        dungeon.Add(twoFloor);
        textBox.text = firstOne.text;
        statePanels = new Dictionary<GameState, GameObject>
        {
            { GameState.eventState, eventPanel },
            { GameState.shopState, shopPanel },
            { GameState.unitDisplayState, unitDisplayPanel }
        };
        currentOne = oneFloor.GetLevels();
        // Set the initial state
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*public void switchUp()
    {
        counter++;
        Debug.Log("Counter: " + counter);
        Debug.Log("CurrentOne Count: " + currentOne.Count);

        if (counter < currentOne.Count)
        {
            Debug.Log("Current Level Text: " + currentOne[counter].text);
            textBox.text = currentOne[counter].text;
            if (currentOne[counter] is ShopLevel shopLevel)
            {
                shopLevel.UpdateLevelUI(shopViewContent, shopPrefab);
                Debug.Log("BEHOLD THE SHOP");
            }
        }
        else
        {
            // Handle case where counter exceeds available levels, e.g., loop back or disable the button
            counter = 0; // Reset counter to start from the first level of the next floor
            int currentFloorIndex = dungeon.IndexOf(oneFloor) + 1;
            if (currentFloorIndex >= dungeon.Count)
            {
                currentFloorIndex = 0; // Cycle back to the first floor if at the end
            }
            currentOne = dungeon[currentFloorIndex].GetLevels();
            Debug.Log("Switching to Floor: " + (currentFloorIndex + 1));
            Debug.Log("New Level Text: " + currentOne[counter].text);
            
            textBox.text = currentOne[counter].text;
            if (currentOne[counter] is ShopLevel shopLevel)
            {
                shopLevel.UpdateLevelUI(shopViewContent, shopPrefab);
                Debug.Log("BEHOLD THE SHOP");
            }
        }
    }*/
    /*
    public void switchUp()
    {
        do
        {
            counter++;
            if (counter >= currentOne.Count)
            {
                counter = 0;
                int currentFloorIndex = dungeon.IndexOf(oneFloor) + 1;
                if (currentFloorIndex >= dungeon.Count)
                {
                    currentFloorIndex = 0; // Cycle back to the first floor if at the end
                }
                currentOne = dungeon[currentFloorIndex].GetLevels();
            }
        } while (!currentOne[counter].CanPlay()); // Skip levels that cannot be played

        textBox.text = currentOne[counter].text;
        if (currentOne[counter] is ShopLevel shopLevel)
        {
            shopLevel.UpdateLevelUI(shopViewContent, shopPrefab);
            Debug.Log("BEHOLD THE SHOP");
        }
    }
    public void PanelChange(int choice){
        switch(choice){
            case 0:
                SetState(GameState.eventState);
                switchUp();
                break;
            case 1:
                SetState(GameState.shopState);
                switchUp();
                break;
            case 2:
                SetState(GameState.unitDisplayState);
                switchUp();
                break;
        }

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
            statePanels[currentState].GetComponent<LevelPanel>().panelText.text = currentState.ToString();
        }
    }
}
*/