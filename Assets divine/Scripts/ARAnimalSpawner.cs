using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using UnityEngine.UI; // <-- ADDED: For Button functionality

/// <summary>
/// Handles animal selection, placement via raycasting, and ensures only one
/// animal is spawned at a time by destroying the previous one.
/// </summary>
public class ARSpawner : MonoBehaviour
{
    [Header("Animal Prefabs")]
    public GameObject dogPrefab;
    public GameObject horsePrefab;
    public GameObject catPrefab;

    [Header("AR Setup Components")]
    [SerializeField]
    private ARRaycastManager arRaycastManager;

    [Header("UI Components")]
    // <-- UPDATED: Now links the Button GameObject for the note/description
    public Button animalNoteButton;
    // <-- NEW: Links the Text component inside the Button
    public TextMeshProUGUI noteButtonText;

    // --- Private State ---
    private GameObject selectedPrefab;
    private GameObject spawnedObject;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        // AR component checks
        if (arRaycastManager == null)
        {
            arRaycastManager = UnityEngine.Object.FindObjectOfType<ARRaycastManager>();
        }

        if (arRaycastManager == null)
        {
            UnityEngine.Debug.LogError("ARRaycastManager not found! AR placement will not work.");
        }

        // UI component checks
        if (animalNoteButton == null || noteButtonText == null)
        {
            UnityEngine.Debug.LogError("Animal Note Button and/or Text is not linked! Animal info will not display.");
        }

        // Initialize button state
        if (animalNoteButton != null)
        {
            // Set the button's initial click action to dismiss the note
            animalNoteButton.onClick.AddListener(HideNoteButton);
            // Hide the button initially
            HideNoteButton();
        }

        DisplayInfoMessage("Select an animal and tap a plane to place it.");
        UnityEngine.Debug.Log("AR Spawner initialized. Select an animal to begin.");
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                // 1. Check if we hit an already placed animal
                if (AttemptDisplayInfo(touch.position))
                {
                    return; // Stop processing if we successfully tapped an animal
                }

                // 2. If no animal was hit, attempt to spawn a new one on a plane.
                AttemptSpawnAnimal(touch.position);
            }
        }
    }

    /// <summary>
    /// Checks if the raycast hits an object with the AnimalInfo component.
    /// </summary>
    private bool AttemptDisplayInfo(UnityEngine.Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (UnityEngine.Physics.Raycast(ray, out hit))
        {
            AnimalInfo info = hit.collider.GetComponent<AnimalInfo>();
            if (info != null)
            {
                // We hit an animal! Show the note button with the info.
                ShowNoteButton($"**{info.animalName}**\n\n{info.description}\n\n(Tap to close)");
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Shows the note button and sets its text content.
    /// </summary>
    private void ShowNoteButton(string message)
    {
        if (animalNoteButton != null && noteButtonText != null)
        {
            noteButtonText.text = message;
            animalNoteButton.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Hides the note button. (Called by the button's OnClick event)
    /// </summary>
    public void HideNoteButton()
    {
        if (animalNoteButton != null)
        {
            animalNoteButton.gameObject.SetActive(false);
            // Optional: Restore a general message when the note is dismissed
            DisplayInfoMessage("Tap an animal to see its description, or select a new animal.");
        }
    }

    /// <summary>
    /// Used for general messages (e.g., when selecting an animal).
    /// </summary>
    private void DisplayInfoMessage(string message)
    {
        // Assuming we need a separate place for general messages (like "Dog selected")
        // If your general messages were going to the note button text, you'd handle it here.
        // For simplicity, we'll just log it and assume the primary UI is the note button.
        UnityEngine.Debug.Log(message);
    }

    private void AttemptSpawnAnimal(UnityEngine.Vector2 screenPosition)
    {
        // Hide the note button before placing a new animal
        HideNoteButton();

        if (selectedPrefab == null)
        {
            DisplayInfoMessage("Please select an animal before tapping the plane.");
            return;
        }

        if (arRaycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            SpawnAnimalAt(hitPose.position, hitPose.rotation);
        }
    }

    private void SpawnAnimalAt(UnityEngine.Vector3 position, UnityEngine.Quaternion rotation)
    {
        if (spawnedObject != null)
        {
            UnityEngine.Object.Destroy(spawnedObject);
            UnityEngine.Debug.Log("Previous animal destroyed.");
        }

        spawnedObject = UnityEngine.Object.Instantiate(selectedPrefab, position, rotation);
        UnityEngine.Debug.Log($"Spawned new animal: {selectedPrefab.name} at {position}");

        AnimalInfo info = spawnedObject.GetComponent<AnimalInfo>();
        if (info != null)
        {
            // Give a hint to the user after placement
            DisplayInfoMessage($"Animal placed: **{info.animalName}**. Now, tap the animal to see its description!");
        }
    }

    // --- Public Methods for UI Button Interaction ---

    public void SelectDog()
    {
        selectedPrefab = dogPrefab;
        DisplayInfoMessage("Dog selected. Tap the plane to place.");
        HideNoteButton(); // Hide any old note when selecting a new animal
    }

    public void SelectHorse()
    {
        selectedPrefab = horsePrefab;
        DisplayInfoMessage("Horse selected. Tap the plane to place.");
        HideNoteButton();
    }

    public void SelectCat()
    {
        selectedPrefab = catPrefab;
        DisplayInfoMessage("Cat selected. Tap the plane to place.");
        HideNoteButton();
    }
}