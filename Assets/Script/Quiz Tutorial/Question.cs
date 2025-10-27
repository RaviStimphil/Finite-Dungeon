using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Question : MonoBehaviour
{
    public string questionText; // The text of the question
    public List<Choice> choices; // List of choices for the question

    // Method to get the next question or null if there isn't one
    public Question GetNextQuestion(int choiceIndex)
    {
        if (choiceIndex >= 0 && choiceIndex < choices.Count)
        {
            Choice selectedChoice = choices[choiceIndex];

            // Check if the choice has conditions and handle them
            if (selectedChoice.HasConditions())
            {
                // Check for custom conditions
                if (selectedChoice.AreConditionsMet())
                {
                    return selectedChoice.nextQuestion; // If conditions are met, go to the next question
                }
                else
                {
                    Debug.Log("Conditions not met for this choice.");
                    return null; // Or return a different question if conditions aren't met
                }
            }
            else
            {
                return selectedChoice.nextQuestion; // Regular question flow
            }
        }
        return null;
    }
}