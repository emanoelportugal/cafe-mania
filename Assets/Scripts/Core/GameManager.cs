using CafeGame.Input;
using CafeGame.Player;
using UnityEngine;

namespace CafeGame.Core
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private InputManager inputManager;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private GridPathfinder pathfinder;

        private void Awake()
        {
            playerController.Initialize(pathfinder);
            inputManager.Initialize(Camera.main);
        }

        private void OnEnable() => inputManager.PauseRequested += HandlePauseRequested;
        private void OnDisable() => inputManager.PauseRequested -= HandlePauseRequested;

        private static void HandlePauseRequested()
        {
            Debug.Log("Pause Requested");
        }
    }
}
