using System.Collections.Generic;
using UnityEngine;

// hàm này chưa setup
public class StateMachine
{
    [SerializeField] private float baseValue; // Giá trị cơ bản (VD: Sức mạnh gốc = 10)
    private List<float> modifiers = new List<float>();

    public float GetValue()
    {
        float finalValue = baseValue;
        foreach (float mod in modifiers)
        {
            finalValue += mod;
        }

        return finalValue;
    }

    public void AddModifier(float modifier)
    {
        if (modifier != 0)
            modifiers.Add(modifier);
    }

    public void RemoveModifier(float modifier)
    {
        if (modifier != 0)
            modifiers.Remove(modifier);
    }
}