using General.Interaction;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


namespace General.MeshCutting
{
    public class CutInputReader : ModeSwitcherBase
    {
        [SerializeField] private Image _lineImage;
        [SerializeField] private XRInteractionManager _interactionManager;
        [SerializeField] private XRInputValueReader<Vector2> _touchInput;

        private IXRFocusInteractable _lastFocused;
        private InteractableMode _currentMode;
        private Vector3 _startPos;
        private Vector3 _endPos;
        private bool _isCutting = false;
        private bool ÑanRead => _lastFocused != null
                                && _currentMode == InteractableMode.CUTTING;


        public UnityEvent<Vector2, Vector2> OnInputCutting;


        private void Update()
        {
            if (ÑanRead == false)
                return;

            Vector2 inputPos = _touchInput.ReadValue();

            if (inputPos != Vector2.zero)
            {
                if (!_isCutting)
                {
                    BeginCut(inputPos);
                }
                else
                {
                    UpdateCut(inputPos);
                }
            }
            else if (_isCutting)
            {
                EndCut();
            }
        }


        private void BeginCut(Vector2 startPos)
        {
            _isCutting = true;
            _startPos = startPos;
            _lineImage.enabled = true;
        }


        private void UpdateCut(Vector2 currentPos)
        {
            _endPos = currentPos;
            UpdateLine(_startPos, _endPos);
        }


        private void EndCut()
        {
            _isCutting = false;
            _lineImage.enabled = false;
            UpdateLine(Vector2.zero, Vector2.zero);

            OnInputCutting?.Invoke(_startPos, _endPos);
        }


        private void UpdateLine(Vector2 firstPos, Vector2 secondPos)
        {
            RectTransform rect = _lineImage.rectTransform;
            Vector2 midpoint = (firstPos + secondPos) / 2f;

            rect.position = midpoint;

            Vector2 dir = firstPos - secondPos;

            _lineImage.material.SetFloat("_Magnitude", dir.magnitude);
            rect.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            rect.localScale = new Vector3(dir.magnitude, 1f, 1f);
        }


        public override void SetMode(InteractableMode mode)
        {
            _currentMode = mode;

            if (mode == InteractableMode.CUTTING)
                _lastFocused = _interactionManager.lastFocused;
        }
    }
}