using UnityEngine;

/// <summary>
/// Simple component to hold data (Name and Description) for an animal prefab.
/// </summary>
public class AnimalInfo : MonoBehaviour
{
    [Header("Display Information")]
    public string animalName = "Unknown Animal";

    [TextArea(3, 5)]
    public string description = "A fascinating creature found in the world.";
}