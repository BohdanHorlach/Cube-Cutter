using General.Placement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


namespace General.Interaction
{
    public class ModeSwitcher : MonoBehaviour
    {
        [SerializeField] private XRInteractionManager _interactionManager;
        [SerializeField] private PlacementMediator _placementMediator;
        [SerializeField] private ModeSwitchersRegister _grabInteractableRegister;
        [SerializeField] private ARSpawnTriggetSwitcher _aRSpawnTriggetSwitcher;


        private void Start()
        {
            _placementMediator.SwitchState(false, true);
            _aRSpawnTriggetSwitcher.SwitchState(false);
        }


        private void SwitchVisualize(bool state)
        {
            _placementMediator.SwitchState(state);
            _aRSpawnTriggetSwitcher.SwitchState(state);
        }


        public void SwitchGrabMode(InteractableMode interactableType)
        {
            foreach (var interactable in _grabInteractableRegister.Registered) 
            {
                interactable.SetMode(interactableType);
            }
        }


        public void SwitchState(InteractableMode mode)
        {
            if (mode == InteractableMode.CUTTING && _interactionManager.lastFocused == null)
                return;

            SwitchVisualize(mode == InteractableMode.GRID_SNAPPING);
            SwitchGrabMode(mode);
        }


        public void SwitchState(int state)
        {
            InteractableMode interactableType = (InteractableMode)state;
            SwitchState(interactableType);
        }
    }
}