using Cysharp.Threading.Tasks;
using Services;
using UnityEngine;

namespace JordanTama.CoreServices
{
    [DependsOnService(typeof(FocusService))]
    public class CursorService : MonoBehaviourService
    {
        // ================================
        // PROPERTIES
        // ================================

        private FocusService FocusService { get; set; }
        private bool CurrentState { get; set; }
        
        // ================================
        // MonoBehaviour
        // ================================

        private void Start()
        {
            SetConfined(true);
        }
        
        // ================================
        // IServiceStandard
        // ================================

        public override async UniTask OnRegistered()
        {
            await base.OnRegistered();
            
            FocusService = Locator.Get<FocusService>();
            FocusService.FocusChanged += OnFocusChanged;
        }

        public override async UniTask OnUnregistered()
        {
            await base.OnUnregistered();
            FocusService.FocusChanged -= OnFocusChanged;
        }
        
        // ================================
        // API
        // ================================

        public void SetConfined(bool confined)
        {
            CurrentState = confined;
            
            Cursor.visible = !confined;
            Cursor.lockState = confined ? CursorLockMode.Confined : CursorLockMode.None;
        }

        // ================================
        // METHODS
        // ================================
        
        private void OnFocusChanged(bool hasFocus)
        {
            if (hasFocus)
                SetConfined(CurrentState);
        }
    }
}