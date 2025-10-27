using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public List<Question> questions; // The list of all questions as GameObjects
    public static List<Question> unansweredQuestions;

    private Question currentQuestion;

    [SerializeField]
    private TMP_Text questionText; // Text for the current question

    [SerializeField]
    private List<Button> choiceButtons; // Buttons for the choices

    [SerializeField]
    private float timeBetweenQuestions = 1f;

    void Start()
    {
        // Initialize unanswered questions
        if (unansweredQuestions == null || unansweredQuestions.Count == 0)
        {
            unansweredQuestions = new List<Question>(questions);
        }

        SetCurrentQuestion();
    }

    public void SetCurrentQuestion()
    {
        if (unansweredQuestions.Count > 0)
        {
            // Select a random question
            int randomQuestionIndex = Random.Range(0, unansweredQuestions.Count);
            currentQuestion = unansweredQuestions[randomQuestionIndex];

            questionText.text = currentQuestion.questionText;

            // Set up choices
            for (int i = 0; i < currentQuestion.choices.Count; i++)
            {
                choiceButtons[i].gameObject.SetActive(true);
                choiceButtons[i].GetComponentInChildren<TMP_Text>().text = currentQuestion.choices[i].choiceText;

                int choiceIndex = i; // Prevent closure issue with index
                choiceButtons[i].onClick.RemoveAllListeners(); // Clear old listeners
                choiceButtons[i].onClick.AddListener(() => OnChoiceSelected(choiceIndex));
            }

            // Hide any extra buttons
            for (int i = currentQuestion.choices.Count; i < choiceButtons.Count; i++)
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
        else
        {
            Debug.Log("No more questions available.");
        }
    }

    public void OnChoiceSelected(int choiceIndex)
    {
        // Check if the choice has any UnityEvents and invoke them
        currentQuestion.choices[choiceIndex].onChoiceSelected.Invoke();

        // Get the next question based on the chosen index
        Question nextQuestion = currentQuestion.GetNextQuestion(choiceIndex);

        // If a valid next question exists, set it as the current question
        if (nextQuestion != null)
        {
            currentQuestion = nextQuestion;
            SetCurrentQuestion(); // Move to the next question
        }
        else
        {
            Debug.Log("End of quiz or no valid next question.");
            // Handle end of the quiz or an invalid choice
        }
    }

    IEnumerator TransitionToNextQuestion()
    {
        yield return new WaitForSeconds(timeBetweenQuestions);
        SetCurrentQuestion(); // Transition to the next question
    }
}