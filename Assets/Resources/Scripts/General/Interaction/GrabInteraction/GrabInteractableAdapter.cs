using System;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;


namespace General.Interaction
{
    public class GrabInteractableAdapter : XRBaseInteractable, IModeSwtiching, IGlobalScaleChanger
    {
        [SerializeField] private GridSnappingInteractable _gridSnapping;
        [SerializeField] private FreeMoveInteractable _freeMove;
        [SerializeField] private InteractableMode _defaultType;

        private GrabBaseInteractable[] _grabInteractables;
        private GrabBaseInteractable _currentInteractable;

        public Action<bool> OnSelectHandling;


        protected override void Awake()
        {
            base.Awake();

            _grabInteractables = new GrabBaseInteractable[] { _gridSnapping, _freeMove};
            SetMode(_defaultType);
        }


        private void Start()
        {
            GlobalScaler.Instance.AddScaler(this);
            ModeSwitchersRegister.Instance.AddSwitcher(this);
        }


        protected override void OnDestroy()
        {
            base.OnDestroy();
            ModeSwitchersRegister.Instance.RemoveSwitcher(this);
            GlobalScaler.Instance.RemoveScaler(this);
        }


        private GrabBaseInteractable FindInteractableByType(InteractableMode interactableType)
        {
            return _grabInteractables.FirstOrDefault(item => item.GrabInteractableType == interactableType);
        }


        private void WithInteractable(Action action)
        {
            if (_currentInteractable == null)
                return;

            action?.Invoke();
        }


        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            WithInteractable(() =>
            {
                base.OnSelectEntered(args);

                if (args.interactorObject is XRRayInteractor rayInteractor)
                {
                    _currentInteractable.PrepareOnSelect(rayInteractor);
                }
            });
        }


        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            WithInteractable(() =>
            {
                base.OnSelectExited(args);
                _currentInteractable.ResetOnUnselect();
            });
        }


        protected override void OnFocusEntered(FocusEnterEventArgs args)
        {
            base.OnFocusEntered(args);
            OnSelectHandling?.Invoke(true);
        }


        protected override void OnFocusExited(FocusExitEventArgs args)
        {
            base.OnFocusExited(args);
            OnSelectHandling?.Invoke(false);
        }


        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            WithInteractable(() =>
            {
                base.ProcessInteractable(updatePhase);

                if (isSelected && isFocused && updatePhase == XRInteractionUpdateOrder.UpdatePhase.Fixed)
                    _currentInteractable.GrabProccesing();
            });
        }


        public void SetMode(InteractableMode mode)
        {
            _currentInteractable = FindInteractableByType(mode);

            WithInteractable(() => _currentInteractable.PrepareOnSwitch());
        }


        public void SetScale(float factor)
        {
            transform.localScale *= 1 + factor;
        }
    }
}