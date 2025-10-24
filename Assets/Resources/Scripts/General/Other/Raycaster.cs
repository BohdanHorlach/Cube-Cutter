using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;


namespace General
{
    public class Raycaster : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager _raycastManager;
        private List<ARRaycastHit> _hits = new List<ARRaycastHit>();

        public static Raycaster Instance { get; private set; }


        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(this);
        }


        public Pose? GetTouchInputPose()
        {
            Vector2 screenPos;

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                screenPos = Touchscreen.current.primaryTouch.position.ReadValue();
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
                screenPos = Mouse.current.position.ReadValue();
            else
                return null;

            if (_raycastManager.Raycast(screenPos, _hits, TrackableType.PlaneWithinPolygon))
                return _hits[0].pose;

            return null;
        }
    }
}