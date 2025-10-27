using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public Transform scrollViewContent;
    public GameObject prefab;
    public GameObject currentHero;
    public List<GameObject> itemList;
    public Button testing;

    public GameObject weaponChoice;
    public GameObject targetChoice;
    

    public GameObject selectedItem;
    public GameObject selectedItemTarget;
    public bool weaponNeeded;
    public string weaponType;



    // Start is called before the first frame update
    void Start()
    {
        //testing.onClick.AddListener(ButtonTest);
        UpdateList();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ButtonTest(){
        Debug.Log("It pressed");
    }
    public void UpdateList(){
        foreach (Transform child in scrollViewContent)
        {
            Destroy(child.gameObject);
        }

        foreach (GameObject itemObject in itemList)
        {
            GameObject newItemButton = Instantiate(prefab, scrollViewContent);
            if (newItemButton.TryGetComponent<ItemButton>(out ItemButton item))
            {
                item.Initialize(itemObject, this);
                item.ChangeItemEffect(itemObject);
                item.ChangeName(itemObject.gameObject.GetComponent<ItemData>().itemName);
                newItemButton.GetComponent<Button>().onClick.AddListener(() => SelectingItem(newItemButton.GetComponent<ItemButton>().originItem)); 
            }
        }
    }

    public void SelectingItem(GameObject item){
        selectedItem = item;
        ItemData itemData = item.GetComponent<ItemData>();

        if(itemData.effectType == ItemData.itemEffect.rankUp || itemData.effectType == ItemData.itemEffect.rankSet){
        weaponNeeded = true;
            
        }
        targetChoice.SetActive(true);
        
    }
    public void SelectingItemTarget(GameObject target){
        selectedItemTarget = target;
        targetChoice.SetActive(true);
        if(weaponNeeded){
            weaponChoice.SetActive(true);
        }
        else{
            ExecuteItem();
        }
    }
    public void SelectingItemWeapon(string weapon){
        weaponType = weapon;
        weaponChoice.SetActive(false);
        ExecuteItem();
    } 
    
    
    
    public void ClearSelectingItem(){
        selectedItem = null;
        selectedItemTarget = null;
        weaponNeeded = false;
        weaponType = "";

        weaponChoice.SetActive(false);
        targetChoice.SetActive(false);
    }
    public void ExecuteItem(){
        selectedItem.GetComponent<ItemData>().ItemExecute(selectedItemTarget, weaponType);
        ClearSelectingItem();
        Debug.Log("Item was used I guess");
    }
    public void AddItem(GameObject toAdd){
        itemList.Add(toAdd);
        UpdateList();
    }
    public void RemoveItem(GameObject toAdd){
        itemList.Remove(toAdd);
        UpdateList();
    }
    /*
    public void UpdateList()
    {
        // Clear the content of the scroll view before populating it with new skills
        foreach (Transform child in scrollViewContent)
        {
            Destroy(child.gameObject);
        }

        foreach (GameObject heroSkill in heroSkills)
        {
            GameObject newSkillButton = Instantiate(prefab, scrollViewContent);
            if (newSkillButton.TryGetComponent<SkillButtonBattle>(out SkillButtonBattle item))
            {
                item.ChangeSkill(heroSkill);
                item.ChangeName(heroSkill.gameObject.GetComponent<SkillData>().skillName);
                //item.ChangeDescription(heroSkill.gameObject.GetComponent<SkillData>().skillDescription);
            }
        }
    }
    */


}
