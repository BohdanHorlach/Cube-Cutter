using UnityEngine;


namespace General.Interaction
{
    public abstract class ModeSwitcherBase : MonoBehaviour, IModeSwtiching
    {
        protected virtual void Start()
        {
            ModeSwitchersRegister.Instance.AddSwitcher(this);
        }


        protected virtual void OnDestroy()
        {
            ModeSwitchersRegister.Instance.RemoveSwitcher(this);
        }


        public abstract void SetMode(InteractableMode mode);
    }
}