using System.Collections.Generic;
using General.Interaction;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.XR.Interaction.Toolkit;


namespace General.MeshCutting
{
    public class MeshCutter : ModeSwitcherBase
    {
        [SerializeField] private ModeSwitcher _modeSwitcher;
        [SerializeField] private InteractorSwitcher _interactorSwitcher;
        [SerializeField] private XRInteractionManager _interactionManager;
        [SerializeField] private CutInputReader _cutInputReader;
        [SerializeField] private VisualEffect[] _cutEffects;

        private const float Y_EFFECTS_OFFSET = 0.01f;
        private Transform _lastFocused;


        private void OnEnable()
        {
            _cutInputReader.OnInputCutting.AddListener(InputCut);
        }


        private void OnDisable()
        {
            _cutInputReader.OnInputCutting.RemoveListener(InputCut);
        }


        private (Vector3, Vector3) GetCutData(Vector2 screenStart, Vector2 screenEnd)
        {
            float distance = Vector3.Distance(_lastFocused.transform.position, Camera.main.transform.position);

            Vector3 startWorld = Camera.main.ScreenToWorldPoint(new Vector3(screenStart.x, screenStart.y, distance));
            Vector3 endWorld = Camera.main.ScreenToWorldPoint(new Vector3(screenEnd.x, screenEnd.y, distance));

            Vector3 cutDir = (endWorld - startWorld).normalized;
            Vector3 midPoint = (startWorld + endWorld) / 2f;

            return (cutDir, midPoint);
        }


        private void PlayEffectOnPoint(int index, Vector3 position)
        {
            _cutEffects[index].transform.position = position + new Vector3(0, Y_EFFECTS_OFFSET, 0);
            _cutEffects[index].Play();
        }


        private void PlayCuttingEffects(List<Vector3> cutPoints)
        {
            if(cutPoints != null && cutPoints.Count >= 2)
            {
                PlayEffectOnPoint(0, cutPoints[0]);
                PlayEffectOnPoint(1, cutPoints[1]);
            }
        }


        private void MakeCut(Vector2 screenStart, Vector2 screenEnd)
        {
            if (_lastFocused == null)
                return;

            (Vector3 cutDirection, Vector3 cutPosition) = GetCutData(screenStart, screenEnd);
            Vector3 normal = Vector3.Cross(cutDirection, Camera.main.transform.forward).normalized;
            CutHelper cutHelper = _lastFocused.GetComponent<CutHelper>();

            List<Vector3> cutPoints = cutHelper.CutMesh(cutPosition, normal);
            PlayCuttingEffects(cutPoints);
        }


        private void CancleCutMode()
        {
            _lastFocused = null;
            _interactorSwitcher.Enable();
            _modeSwitcher.SwitchState(InteractableMode.FREE_MOVE);
        }


        public void InputCut(Vector2 screenStart, Vector2 screenEnd)
        {
            MakeCut(screenStart, screenEnd);
            CancleCutMode();
        }


        public override void SetMode(InteractableMode mode)
        {
            if (_interactionManager.lastFocused == null)
                return;

            if(mode == InteractableMode.CUTTING)
                _lastFocused = _interactionManager.lastFocused.transform;
        }
    }
}