using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;


namespace General.Interaction
{
    [System.Serializable]
    public class FreeMoveInteractable : GrabBaseInteractable
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private Renderer _visualize;
        [SerializeField] private float _moveSpeed = 1f;

        [Header("Joint Setup")]
        [SerializeField] private float _positionSpring = 1000f;
        [SerializeField] private float _positionDamper = 100f;

        private static Rigidbody _handleRb;
        private static GameObject _jointContainer;

        private XRInputValueReader<Vector2> _directionInput;
        private ConfigurableJoint _joint;
        private Transform _parentBuffer;

        public override InteractableMode GrabInteractableType => InteractableMode.FREE_MOVE;


        private void EnshureHaveGrabHandle()
        {
            if (_handleRb != null)
                return;

            GameObject handle = new GameObject("GrabHandle");
            _handleRb = handle.AddComponent<Rigidbody>();
            _handleRb.isKinematic = true;
        }


        private void CreateJointContainer(Vector3 tapPos)
        {
            if ( _jointContainer == null)
                _jointContainer = new GameObject("JointContainer");

            _jointContainer.transform.position = tapPos;
        }


        private void ReparentRigidbody()
        {
            _parentBuffer = _rigidbody.transform.parent;
            _rigidbody.transform.SetParent(_jointContainer.transform, true);
        }


        private void ConfigureJoint(Vector3 tapPos)
        {
            _joint = _rigidbody.gameObject.AddComponent<ConfigurableJoint>();
            _joint.connectedBody = _handleRb;
            _joint.configuredInWorldSpace = true;

            _joint.anchor = _rigidbody.transform.InverseTransformPoint(tapPos);
            _joint.connectedAnchor = Vector3.zero;

            _joint.xMotion = _joint.yMotion = _joint.zMotion = ConfigurableJointMotion.Limited;
            _joint.angularXMotion = _joint.angularYMotion = _joint.angularZMotion = ConfigurableJointMotion.Free;

            var drive = new JointDrive
            {
                positionSpring = _positionSpring,
                positionDamper = _positionDamper,
                maximumForce = Mathf.Infinity
            };

            _joint.xDrive = _joint.yDrive = _joint.zDrive = drive;
        }


        private void SetupJoint(Vector3 tapPos)
        {
            CreateJointContainer(tapPos);
            ReparentRigidbody();
            ConfigureJoint(tapPos);
        }


        private Vector3 GetMoveDirection(Vector3 input)
        {
            Transform cam = Camera.main.transform;

            Vector3 right = cam.right;
            Vector3 up = Vector3.up;

            return input.x * right + input.y * up;
        }


        public override void PrepareOnSwitch()
        {
            _rigidbody.useGravity = true;
            _rigidbody.isKinematic = false;
        }


        public override void PrepareOnSelect(XRRayInteractor interactor)
        {
            _directionInput = interactor.translateManipulationInput;

            Vector3 tapPos = Raycaster.Instance.GetTouchInputPose()?.position ?? _visualize.transform.position;

            EnshureHaveGrabHandle();
            _handleRb.transform.position = tapPos;

            SetupJoint(tapPos);
        }


        public override void ResetOnUnselect()
        {
            if (_joint != null)
                Object.Destroy(_joint);

            _rigidbody.transform.SetParent(_parentBuffer, true);

            _rigidbody.angularDamping = 0f;
            _rigidbody.linearDamping = 0f;
        }


        public override void GrabProccesing()
        {
            Vector2 input = _directionInput.ReadValue();

            if (input == Vector2.zero)
                return;

            Vector3 moveDir = GetMoveDirection(input);
            Vector3 targetDelta = moveDir * _moveSpeed * Time.fixedDeltaTime;
            _handleRb.MovePosition(_handleRb.position + targetDelta);
        }
    }
}