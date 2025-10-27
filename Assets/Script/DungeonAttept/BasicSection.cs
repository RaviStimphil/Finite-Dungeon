using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BasicSection : Section
{
    public int number;

    public BasicSection(string namo, int num) : base (namo){
        number = num;
    }
}
