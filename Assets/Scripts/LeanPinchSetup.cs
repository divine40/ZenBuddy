using UnityEngine;
using Lean.Touch;

public class LeanPinchSetup : MonoBehaviour
{
    void Awake()
    {
        LeanPinchScale pinch = GetComponent<LeanPinchScale>();
        if (pinch != null)
        {
            pinch.Camera = Camera.main;  // automatically picks AR Camera
        }
    }
}
