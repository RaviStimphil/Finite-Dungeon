using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillMenuBattle : MonoBehaviour
{
    public Transform scrollViewContent;
    public GameObject prefab;
    public GameObject currentHero;
    public List<GameObject> heroSkills;

    void Start()
    {
    }

    public void SelectHero(GameObject chosenHero)
    {
        currentHero = chosenHero;
        heroSkills = currentHero.GetComponent<UnitSkillList>().skills;
        UpdateList(); // Update the list after setting the current hero
    }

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

                item.ChangeSource(currentHero);
                item.ChangeSkill(heroSkill);
                item.ChangeName(heroSkill.gameObject.GetComponent<SkillData>().skillName);
                //item.ChangeDescription(heroSkill.gameObject.GetComponent<SkillData>().skillDescription);
            }
        }
    }
}