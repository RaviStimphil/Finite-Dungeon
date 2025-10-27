using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DungeonManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Section tester = new ShopSection("Hi", "LOLEOWEWRFF");
        
        PrintType(tester);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PrintType(Section sect){
        if(sect is BasicSection basic){
            Debug.Log(basic.number);
        }
        else if(sect is ShopSection shop){
            Debug.Log(shop.itemName);
        }
        else{
            Debug.Log("Lol");
        }
    }
}
