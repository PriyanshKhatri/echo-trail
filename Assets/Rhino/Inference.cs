// Assets/Rhino/Inference.cs
using System;
using System.Collections.Generic;

/// <summary>
/// Simple representation of a Rhino inference result.
/// </summary>
[Serializable]
public class Inference
{
    /// <summary>
    /// True if Rhino understood the command within the context.
    /// </summary>
    public bool IsUnderstood { get; set; }

    /// <summary>
    /// The intent name (e.g., "walk", "turn_left").
    /// </summary>
    public string Intent { get; set; }

    /// <summary>
    /// Optional slot values returned by Rhino (if your context defines them).
    /// </summary>
    public Dictionary<string, string> Slots { get; set; }

    public Inference()
    {
        Slots = new Dictionary<string, string>();
    }

    public override string ToString()
    {
        string slotString = "";
        foreach (var kvp in Slots)
        {
            slotString += $"{kvp.Key}:{kvp.Value}, ";
        }

        return $"[Inference] Understood: {IsUnderstood}, Intent: {Intent}, Slots: {slotString}";
    }
}
