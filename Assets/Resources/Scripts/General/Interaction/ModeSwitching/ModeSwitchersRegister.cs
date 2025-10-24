using System.Collections.Generic;


namespace General.Interaction
{
    public class ModeSwitchersRegister : ModeSwitcherBase
    {
        private List<IModeSwtiching> _buffer = new();
        private InteractableMode _currentMode;


        public static ModeSwitchersRegister Instance;
        public List<IModeSwtiching> Registered { get => _buffer; }


        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(this);
        }


        public void AddSwitcher(IModeSwtiching swticher)
        {
            _buffer.Add(swticher);
            swticher.SetMode(_currentMode);
        }


        public void RemoveSwitcher(IModeSwtiching swticher)
        {
            _buffer.Remove(swticher);
        }


        public override void SetMode(InteractableMode mode)
        {
            _currentMode = mode;
        }
    }
}