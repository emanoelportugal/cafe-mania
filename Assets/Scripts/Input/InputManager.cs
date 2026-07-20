using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CafeGame.Input
{
    public sealed class InputManager : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        public event Action<Vector2> SelectRequested;
        public event Action PauseRequested;
        private InputAction pointAction;
        private InputAction selectAction;
        private InputAction pauseAction;
        private Camera worldCamera;

        public void Initialize(Camera cameraToUse) => worldCamera = cameraToUse;

        private void Awake()
        {
            InputActionMap gameplay = inputActions.FindActionMap("Gameplay", true);
            pointAction = gameplay.FindAction("Point", true);
            selectAction = gameplay.FindAction("Select", true);
            pauseAction = gameplay.FindAction("Pause", true);
        }

        private void OnEnable()
        {
            inputActions.Enable();
            selectAction.performed += OnSelect;
            pauseAction.performed += OnPause;
        }

        private void OnDisable()
        {
            selectAction.performed -= OnSelect;
            pauseAction.performed -= OnPause;
            inputActions.Disable();
        }

        private void OnSelect(InputAction.CallbackContext context)
        {
            if (worldCamera == null) return;
            Vector3 world = worldCamera.ScreenToWorldPoint(pointAction.ReadValue<Vector2>());
            SelectRequested?.Invoke(world);
        }

        private void OnPause(InputAction.CallbackContext context) => PauseRequested?.Invoke();
    }
}
