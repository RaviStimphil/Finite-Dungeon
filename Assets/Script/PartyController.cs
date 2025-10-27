using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PartyController : MonoBehaviour
{
    private static PartyController instance;
    public List<GameObject> heroList;
    
    // Start is called before the first frame update
    void Awake(){
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Prevent this object from being destroyed when changing scenes
        }
        else
        {
            Destroy(gameObject); // If an instance already exists, destroy the new one
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void Start()
    {
        
    }
    void OnDestroy()
    {
        // Unsubscribe from the event when this object is destroyed
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Find the StoryManager in the new scene
        NonCombatManager nonCombatManager = FindObjectOfType<NonCombatManager>();
        
        if (nonCombatManager != null)
        {
            
            Debug.Log(nonCombatManager.name);
            nonCombatManager.UpdateUnits(heroList);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

}
