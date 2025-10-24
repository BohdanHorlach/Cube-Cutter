using System.Collections.Generic;
using UnityEngine;


namespace General.Interaction
{
    public class GlobalScaler : MonoBehaviour
    {
        private List<IGlobalScaleChanger> _scalers = new();
        private float _currentScale = 0;

        public static GlobalScaler Instance;


        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(this);
        }


        public void AddScaler(IGlobalScaleChanger scaleChanger)
        {
            _scalers.Add(scaleChanger);

            scaleChanger.SetScale(_currentScale);
        }

        
        public void RemoveScaler(IGlobalScaleChanger scaleChanger)
        {
            _scalers.Remove(scaleChanger);
        }


        public void SetScale(float factor)
        {
            foreach (var scaler in _scalers)
                scaler.SetScale(factor);

            _currentScale += factor;
        }
    }
}