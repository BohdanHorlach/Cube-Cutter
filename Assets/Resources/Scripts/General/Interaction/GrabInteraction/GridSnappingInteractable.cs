using General.Placement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;


namespace General.Interaction
{
    [System.Serializable]
    public class GridSnappingInteractable : GrabBaseInteractable
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Renderer _visualize;
        [SerializeField] private float _rotateRepeatDelay = 0.5f;
        [SerializeField] private float _rotationStep = 90f;
        [SerializeField] private float _scaleSpeed = 0.5f;
        [SerializeField] private Vector2 _scaleLimits = new Vector2(0.3f, 3f);

        private const float ROTATE_THRESHOLD = 0.5f;
        private const float SCALE_THRESHOLD = 0.01f;

        private PlacementMediator _mediator;
        private XRInputValueReader<Vector2> _rotateInput;
        private XRInputValueReader<float> _scaleInput;

        private Vector3? _lastSnappedPosition;
        private float _timer = 0f;
        private int _lastDirection = 0;

        public override InteractableMode GrabInteractableType => InteractableMode.GRID_SNAPPING;


        public GridSnappingInteractable()
        {
            _mediator = PlacementMediator.Instance;
        }


        private void RotateStep(int direction)
        {
            Vector3 leftBottom = _visualize.bounds.min;
            float currentY = _visualize.transform.rotation.eulerAngles.y;
            float snappedY = Mathf.Round(currentY / _rotationStep) * _rotationStep;
            snappedY += direction * _rotationStep;

            _visualize.transform.rotation = Quaternion.Euler(0f, snappedY, 0f);

            Vector3 newLeftBottom = _visualize.bounds.min;
            Vector3 offset = leftBottom - newLeftBottom;

            _visualize.transform.position += offset;
        }


        private int GetRotateDirection(Vector2 rotate)
        {
            if (rotate.x > ROTATE_THRESHOLD) 
                return 1;
            else if (rotate.x < -ROTATE_THRESHOLD) 
                return -1;

            return 0;
        }


        private void MoveToNextCell()
        {
            Pose? pose = Raycaster.Instance.GetTouchInputPose();
            Vector3 targetPosition = pose?.position ?? _rigidbody.transform.position;

            PlacementGrid currentGrid = _mediator.GetNearestPlane(targetPosition);
            Vector3 snapped = currentGrid.GetNearestCell(targetPosition);
            _rigidbody.transform.position = snapped;
            _lastSnappedPosition = snapped;
        }


        private void Rotate()
        {
            Vector2 rotate = _rotateInput.ReadValue();
            int direction = GetRotateDirection(rotate);

            _timer += Time.deltaTime;

            if (direction == 0)
            {
                _lastDirection = direction;
                return;
            }
            else if (_rotateRepeatDelay <= _timer || _lastDirection != direction)
            {
                _lastDirection = direction;

                RotateStep(direction);
                _timer = 0;
            }
        }


        private void Scale()
        {
            if (_scaleInput == null) 
                return;

            float scaleDelta = _scaleInput.ReadValue();
            
            if (Mathf.Abs(scaleDelta) > SCALE_THRESHOLD)
            {
                Vector3 newScale = _rigidbody.transform.localScale +
                                   Vector3.one * scaleDelta * _scaleSpeed * Time.deltaTime;

                float clamped = Mathf.Clamp(newScale.x, _scaleLimits.x, _scaleLimits.y);
                _rigidbody.transform.localScale = new Vector3(clamped, clamped, clamped);
            }
        }


        public override void PrepareOnSwitch()
        {
            _rigidbody.isKinematic = true;
            _rigidbody.useGravity = false;
        }


        public override void PrepareOnSelect(XRRayInteractor interactor)
        {
            _rigidbody.transform.rotation = Quaternion.identity;
            _rotateInput = interactor.rotateManipulationInput;
            _scaleInput = interactor.scaleDistanceDeltaInput;
        }


        public override void ResetOnUnselect()
        {
            _rigidbody.transform.position = _lastSnappedPosition ?? _rigidbody.transform.position;
            _lastDirection = 0;
            _timer = 0;
        }


        public override void GrabProccesing()
        {
            MoveToNextCell();
            Rotate();   
            Scale();
        }
    }
}