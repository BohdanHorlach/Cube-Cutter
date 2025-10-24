using General.Interaction;
using UnityEngine;


namespace UI
{
    public class ScaleButton : MonoBehaviour
    {
        [SerializeField] private GlobalScaler _scaler;
        [SerializeField] private float _scaleFactor = 0.05f;


        public void OnClick()
        {
            _scaler.SetScale(_scaleFactor);
        }
    }
}