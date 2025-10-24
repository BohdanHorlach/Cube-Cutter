using General.Interaction;
using UnityEngine;


namespace VFX
{
    public class SelectVisualizer : MonoBehaviour
    {
        [SerializeField] private GrabInteractableAdapter _interactable;
        [SerializeField] private GameObject _visualize;


        private void Awake()
        {
            _visualize.SetActive(false);
        }


        private void OnEnable()
        {
            _interactable.OnSelectHandling += OnSelectHandling;
        }


        private void OnDisable()
        {
            _interactable.OnSelectHandling -= OnSelectHandling;
        }


        private void OnSelectHandling(bool isSelected)
        {
            _visualize.SetActive(isSelected);
        }
    }
}