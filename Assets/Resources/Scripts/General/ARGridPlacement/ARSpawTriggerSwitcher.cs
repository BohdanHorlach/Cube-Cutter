using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets;


namespace General.Placement
{
    public class ARSpawnTriggetSwitcher : MonoBehaviour
    {
        [SerializeField] private ARInteractorSpawnTrigger _spawnTrigger;

        public bool CurrentState { get; private set; } = true;


        private void Awake()
        {
            _spawnTrigger.canTriggered = CurrentState;
        }


        public void SwitchState(bool? primaryState = null)
        {
            bool nextState = primaryState ?? !CurrentState;

            _spawnTrigger.canTriggered = nextState;
            CurrentState = nextState;
        }


        //Need for ui button
        public void ForceChange(bool state)
        {
            SwitchState(state);
        }
    }
}