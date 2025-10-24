using DG.Tweening;
using UnityEngine;


namespace UI
{
    public class UIElementView : MonoBehaviour
    {
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private Vector2 _hidePosition;
        [SerializeField] private float _transitionDuration = 0.7f;
        [SerializeField] private bool _isHideOnAwake = false;

        private Vector2 _originPosition;
        private bool _isHide = false;

        public bool IsHide => _isHide;


        private void Awake()
        {
            _isHide = _isHideOnAwake;
            _originPosition = _rectTransform.anchoredPosition;

            if (_isHide)
                _rectTransform.anchoredPosition = _hidePosition;
        }


        private void SwitchState(bool toShow)
        {
            _isHide = !toShow;
            Vector2 endPosition = toShow ? _originPosition : _hidePosition;

            _rectTransform.DOAnchorPos(endPosition, _transitionDuration);
        }


        public void Show() => SwitchState(true);
        public void Hide() => SwitchState(false);
    }
}