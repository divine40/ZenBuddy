using System.Collections.Generic;
using UnityEngine;
// ** NOTE: This script assumes you are using AR Foundation in Unity **
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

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
    // The ARRaycastManager is essential for detecting planes/surfaces
    [SerializeField]
    private ARRaycastManager arRaycastManager;

    // --- Private State ---
    private GameObject selectedPrefab;
    private GameObject spawnedObject; // Reference to the currently visible animal
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        // Ensure the ARRaycastManager is linked, or try to find it automatically
        if (arRaycastManager == null)
        {
            arRaycastManager = FindObjectOfType<ARRaycastManager>();
        }

        if (arRaycastManager == null)
        {
            Debug.LogError("ARRaycastManager not found! AR placement will not work.");
        }

        Debug.Log("AR Spawner initialized. Select an animal to begin.");
    }

    void Update()
    {
        // 1. Check if the user has touched the screen
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // 2. Only proceed if the touch just started (to prevent double-spawning from a single continuous tap)
            if (touch.phase == TouchPhase.Began)
            {
                AttemptSpawnAnimal(touch.position);
            }
        }
    }

    /// <summary>
    /// Checks for a raycast intersection and initiates spawning if successful.
    /// </summary>
    /// <param name="screenPosition">The screen coordinates of the user's tap.</param>
    private void AttemptSpawnAnimal(Vector2 screenPosition)
    {
        // Guard Clauses
        if (selectedPrefab == null)
        {
            Debug.LogWarning("Please select an animal before tapping the plane.");
            return;
        }

        // Raycast against trackables (e.g., planes, feature points)
        if (arRaycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            // The hit with the shortest distance is the first one in the list
            Pose hitPose = hits[0].pose;
            SpawnAnimalAt(hitPose.position, hitPose.rotation);
        }
    }

    /// <summary>
    /// Destroys the existing animal and spawns the new one at the target location.
    /// </summary>
    /// <param name="position">The world position for placement.</param>
    /// <param name="rotation">The world rotation for placement.</param>
    private void SpawnAnimalAt(Vector3 position, Quaternion rotation)
    {
        // --- CORE FIX: Cleanup previous animal ---
        if (spawnedObject != null)
        {
            // Destroy the old animal instance to ensure only one is visible
            Destroy(spawnedObject);
            Debug.Log("Previous animal destroyed.");
        }

        // Instantiate the new animal
        spawnedObject = Instantiate(selectedPrefab, position, rotation);
        Debug.Log($"Spawned new animal: {selectedPrefab.name} at {position}");
    }

    // --- Public Methods for UI Button Interaction ---

    /// <summary>
    /// Called by the Dog button to select the Dog prefab.
    /// </summary>
    public void SelectDog()
    {
        selectedPrefab = dogPrefab;
        Debug.Log("Dog selected. Tap the plane to place.");
    }

    /// <summary>
    /// Called by the Horse button to select the Horse prefab.
    /// </summary>
    public void SelectHorse()
    {
        selectedPrefab = horsePrefab;
        Debug.Log("Horse selected. Tap the plane to place.");
    }

    /// <summary>
    /// Called by the Cat button to select the Cat prefab.
    /// </summary>
    public void SelectCat()
    {
        selectedPrefab = catPrefab;
        Debug.Log("Cat selected. Tap the plane to place.");
    }
}