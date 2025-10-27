using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemButton : MonoBehaviour
{
    public GameObject originItem;
    public Inventory inventory;
    public Sprite itemIcon;
    public TMP_Text itemName;
    public bool starter;

    // Start is called before the first frame update
    void Start()
    {
        //ItemData itemy = originItem.gameObject.GetComponent<ItemData>();
        //starter = true;
        //itemName.text = itemy.itemName;
    }
    public void Initialize(GameObject itemObject, Inventory inventoryScript)
    {
        originItem = itemObject;
        inventory = inventoryScript;
    }
    public void ChangeItemEffect(GameObject skilling){
        originItem = skilling; 
    }
    public void ChangeName(string texting){
        itemName.text = texting;
    }
    public void RemoveItem(){
        inventory.RemoveItem(originItem);
        Destroy(this.gameObject); 
    }

    
}
