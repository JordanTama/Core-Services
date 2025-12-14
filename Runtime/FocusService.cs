using System;
using Services;

namespace JordanTama.CoreServices
{
    public class FocusService : MonoBehaviourService
    {
        // ================================
        // FIELDS
        // ================================

        private bool _hasFocus;
        
        // ================================
        // EVENTS
        // ================================

        public event Action<bool> FocusChanged;
        
        // ================================
        // PROPERTIES
        // ================================

        public bool HasFocus
        {
            get => _hasFocus;
            private set
            {
                if (_hasFocus == value)
                    return;
                
                _hasFocus = value;
                FocusChanged?.Invoke(_hasFocus);
            }
        }
        
        // ================================
        // MonoBehaviour
        // ================================

        protected override void Awake()
        {
            base.Awake();
            HasFocus = true;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            HasFocus = hasFocus;
        }
    }
}