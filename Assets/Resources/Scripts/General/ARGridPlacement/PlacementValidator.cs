using General.Interaction;
using System;
using System.Collections.Generic;
using UnityEngine;


namespace General.Placement
{
    public class PlacementValidator : ModeSwitcherBase
    {
        [SerializeField] private Collider[] _colliders;
        [SerializeField] private Transform _pivot;

        private static List<PlacementValidator> _instances;
        private static bool _hasAnyCollision = false;
        
        private List<Collider> _collisions = new();
        private Vector3 _lastCorrectPosition;
        private Quaternion _lastCorrectQuaternion;
        private InteractableMode _grabModeBuffer;
        private bool _hasLocalCollision => _collisions.Count > 0;
        private bool _isCreatedOnThisPass;

        public Action<bool> OnCollisionUpdate;


        private void OnEnable()
        {
            _lastCorrectPosition = _pivot.transform.position;

            if (_instances == null)
                _instances = new();

            _instances.Add(this);
            _isCreatedOnThisPass = true;
        }


        private void OnDisable()
        {
            _instances.Remove(this);
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlacementValidator validator))
            {
                _collisions.Add(other);
                OnCollisionUpdate.Invoke(true);
                _hasAnyCollision = true;
            }
        }


        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlacementValidator validator) && _collisions.Contains(other))
                _collisions.Remove(other);

            if (_hasLocalCollision == false)
                UpdateGlobalCollisionState();
        }


        private void UpdateGlobalCollisionState()
        {
            _hasAnyCollision = false;
            OnCollisionUpdate.Invoke(false);

            foreach (var instance in _instances)
            {
                if (instance._hasLocalCollision)
                {
                    _hasAnyCollision = true;
                    break;
                }
            }
        }


        private void SwitchCollidersState()
        {
            bool toTrigger = _grabModeBuffer == InteractableMode.GRID_SNAPPING;

            foreach (Collider collider in _colliders)
                collider.isTrigger = toTrigger;
        }


        private void ResetPosition()
        {
            if (_isCreatedOnThisPass && _hasAnyCollision)
                Destroy(_pivot.gameObject);

            if (_hasAnyCollision == false)
                return;

            _pivot.rotation = Quaternion.identity;
            _pivot.position = _lastCorrectPosition;
            
            UpdateGlobalCollisionState();
            OnCollisionUpdate.Invoke(false);
        }


        public override void SetMode(InteractableMode mode)
        {
            if (mode == InteractableMode.CUTTING)
                return;

            _grabModeBuffer = mode;

            if (mode == InteractableMode.GRID_SNAPPING)
            {
                _lastCorrectPosition = _pivot.position;
                _lastCorrectQuaternion = _pivot.rotation;
            }
            else
            {
                ResetPosition();
                _isCreatedOnThisPass = false;
            }

            Invoke(nameof(SwitchCollidersState), Time.deltaTime);
        }
    }
}