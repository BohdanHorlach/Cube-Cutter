using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace General.Interaction
{
    [System.Serializable]
    public abstract class GrabBaseInteractable
    {
        public abstract InteractableMode GrabInteractableType { get; }


        public abstract void PrepareOnSwitch();
        public abstract void PrepareOnSelect(XRRayInteractor interactor);
        public abstract void ResetOnUnselect();
        public abstract void GrabProccesing();
    }
}