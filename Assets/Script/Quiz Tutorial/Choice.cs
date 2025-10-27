using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Choice
{
    public string choiceText; // Text for this choice
    public Question nextQuestion; // The next question this choice leads to
    public UnityEvent onChoiceSelected; // UnityEvent triggered when selected

    // Add conditions here (for example, player stats, inventory, etc.)
    public bool requireCondition; // If true, this choice has conditions
    public int requiredStrength; // Example condition

    // Check if the choice has conditions
    public bool HasConditions()
    {
        return requireCondition;
    }

    // Method to check if conditions are met
    public bool AreConditionsMet()
    {
        // Example condition: check player strength
        /*if (PlayerStats.instance.strength >= requiredStrength)
        {
            return true;
        }*/
        return false;
    }
}
