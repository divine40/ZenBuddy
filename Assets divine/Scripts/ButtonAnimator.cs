using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// Provides visual feedback by scaling the button up on hover/press 
/// and back down when interaction stops. Attach this to any UI Button.
/// </summary>
public class ButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    // The initial scale of the button, stored on Start.
    private Vector3 originalScale;

    [Header("Animation Settings")]
    [Tooltip("The scale factor when the mouse hovers over the button (e.g., 1.1)")]
    public float hoverScale = 1.05f;

    [Tooltip("The scale factor when the button is actively pressed (e.g., 0.95)")]
    public float pressScale = 0.9f;

    [Tooltip("How quickly the button animates to the target scale.")]
    public float animationSpeed = 0.15f;

    private void Start()
    {
        // Store the original scale when the game starts.
        originalScale = transform.localScale;

        // Ensure the component is attached to a button or clickable element for IPointer interfaces to work.
        if (GetComponent<UnityEngine.UI.Button>() == null && GetComponent<UnityEngine.UI.Selectable>() == null)
        {
            UnityEngine.Debug.LogWarning($"ButtonAnimator on {gameObject.name} may not function correctly. It requires a Button or Selectable component.");
        }
    }

    // --- IPointerEnterHandler (Fires when the pointer/finger enters the button area) ---
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Only animate on platforms where hovering is possible (e.g., PC/Editor)
        if (!Input.touchSupported)
        {
            AnimateToScale(originalScale * hoverScale);
        }
    }

    // --- IPointerExitHandler (Fires when the pointer/finger leaves the button area) ---
    public void OnPointerExit(PointerEventData eventData)
    {
        // Only animate on platforms where hovering is possible
        if (!Input.touchSupported)
        {
            AnimateToScale(originalScale);
        }
    }

    // --- IPointerDownHandler (Fires when the button is first clicked or touched) ---
    public void OnPointerDown(PointerEventData eventData)
    {
        AnimateToScale(originalScale * pressScale);
    }

    // --- IPointerUpHandler (Fires when the button is released) ---
    public void OnPointerUp(PointerEventData eventData)
    {
        // When released, immediately return to the original scale
        AnimateToScale(originalScale);
    }

    /// <summary>
    /// Starts a coroutine to smoothly transition the button's scale.
    /// </summary>
    /// <param name="targetScale">The desired Vector3 scale.</param>
    private void AnimateToScale(Vector3 targetScale)
    {
        // Stop any existing animation to prevent conflict
        StopAllCoroutines();
        StartCoroutine(ScaleCoroutine(targetScale));
    }

    private IEnumerator ScaleCoroutine(Vector3 targetScale)
    {
        Vector3 startScale = transform.localScale;
        float startTime = Time.time;
        float duration = animationSpeed;

        while (Time.time < startTime + duration)
        {
            float t = (Time.time - startTime) / duration;
            // Use smooth step for a nice easing effect
            transform.localScale = Vector3.Lerp(startScale, targetScale, t * t * (3f - 2f * t));
            yield return null;
        }

        // Ensure the scale is exactly the target scale when the coroutine finishes
        transform.localScale = targetScale;
    }
}