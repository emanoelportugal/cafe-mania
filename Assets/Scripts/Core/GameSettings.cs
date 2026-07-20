using UnityEngine;

namespace CafeGame.Core
{
    [CreateAssetMenu(menuName = "Cafe Game/Settings/Game Settings")]
    public sealed class GameSettings : ScriptableObject
    {
        [SerializeField] private LayerMask walkableLayer;
        [SerializeField] private LayerMask interactableLayer;

        public LayerMask WalkableLayer => walkableLayer;
        public LayerMask InteractableLayer => interactableLayer;
    }
}
