using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;


namespace General.Interaction
{
    public class InteractorSwitcher : MonoBehaviour
    {
        [SerializeField] private XRRayInteractor _rayInteractor;
        
        public bool IsEnable { get; private set; } = true;


        private void Switch(bool enable)
        {
            IsEnable = enable;
            _rayInteractor.enabled = enable;
        }


        public void Enable() => Switch(true);
        public void Disable() => Switch(false);
    }
}