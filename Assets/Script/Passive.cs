using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PassiveType
    {
        OnAttack,
        OnDefend,
        OnDamageTaken,
        OnHeal,
        // Add other passive types as needed
    }

public class Passive : MonoBehaviour
{
    
    public string name;
    public PassiveType type;
    public System.Action<GameObject, GameObject> effect; // Action to apply the effect

    public Passive(string name, PassiveType type, System.Action<GameObject, GameObject> effect)
    {
        this.name = name;
        this.type = type;
        this.effect = effect;
    }

    public void Trigger(GameObject source, GameObject target)
    {
        effect?.Invoke(source, target);
    }
    
}
