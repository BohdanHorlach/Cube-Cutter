using DG.Tweening;
using UnityEngine;


namespace General.Placement
{
    [System.Serializable]
    public class GridVisualizer
    {
        [SerializeField] private Renderer _renderer;
        [SerializeField] private Tween _showTween;
        [SerializeField] private Material _originMaterial;
        [SerializeField] private float _showDuration = 1.5f;
        [SerializeField] private float _height = 0.01f;
        [SerializeField, Range(0.01f, 1f)] private float _lineWidth = 0.1f;

        private static bool _isHide = true;


        public void Initialize()
        {
            Material instance = new Material(_originMaterial);
            _renderer.material = instance;
        }


        public void UpdateVizualize(Vector2 size, float columns, float rows)
        {
            _renderer.transform.localPosition = Vector3.zero;
            _renderer.transform.localScale = new Vector3(size.x, _height, size.y);
            _renderer.material.SetVector("_Size", new Vector4(columns, rows));
            _renderer.material.SetFloat("_LineWidth", 1 - _lineWidth);
        }


        public void SwitchShowState(bool toShow, bool isForce)
        {
            _showTween.Kill();

            float startAlpha = _renderer.material.GetFloat("_Alpha");
            float targetAlpha = toShow ? 1 : 0;

            _isHide = !toShow;

            if (isForce)
            {
                _renderer.material.SetFloat("_Alpha", targetAlpha);
                return;
            }

            _showTween = DOVirtual.Float(
                startAlpha,
                targetAlpha,
                _showDuration,
                value => _renderer.material.SetFloat("_Alpha", value)
            );
        }


        public void Enable()
        {
            float alpha = _isHide ? 0 : 1;
            Debug.Log($"aplha: {alpha}, is hide: {_isHide}");
            _renderer.material.SetFloat("_Alpha", alpha);
        }


        public void Disable()
        {
            _showTween.Kill();
        }
    }
}