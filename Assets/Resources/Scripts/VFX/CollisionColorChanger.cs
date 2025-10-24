using General.Placement;
using UnityEngine;
using UnityEngine.Rendering;


namespace VFX
{
    public class CollisionColorChanger : MonoBehaviour
    {
        [SerializeField] private Renderer[] _renderers;
        [SerializeField] private PlacementValidator _validator;
        [SerializeField] private Color _collisionColor = Color.red;

        private Color[] _baseColor;
        private int[] _baseRenderQueue;


        private void Awake()
        {
            Initialize();
        }


        private void OnEnable()
        {
            _validator.OnCollisionUpdate += SetColorByCollisionState;
        }


        private void OnDestroy()
        {
            _validator.OnCollisionUpdate -= SetColorByCollisionState;
        }


        private void Initialize()
        {
            _baseColor = new Color[_renderers.Length];
            _baseRenderQueue = new int[_renderers.Length];

            for (int i = 0; i < _renderers.Length; i++)
            {
                _baseColor[i] = _renderers[i].material.color;
                _baseRenderQueue[i] = _renderers[i].material.renderQueue;
            }
        }


        private void SetColorByCollisionState(bool haveCollision)
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].material.color = haveCollision ? _collisionColor : _baseColor[i];
            }
        }
    }
}