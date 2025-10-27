using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShopSection : Section
{
   public string itemName;

   public ShopSection(string name, string iName) : base (name){
        itemName = iName;
   }
}
