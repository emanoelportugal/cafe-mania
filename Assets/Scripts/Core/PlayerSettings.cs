using UnityEngine;

namespace CafeGame.Core
{
    [CreateAssetMenu(menuName = "Cafe Game/Settings/Player Settings")]
    public sealed class PlayerSettings : ScriptableObject
    {
        [Min(0.1f)] [SerializeField] private float movementSpeed = 3.5f;
        [Min(0.01f)] [SerializeField] private float stoppingDistance = 0.08f;
        [Min(0.1f)] [SerializeField] private float interactionDistance = 0.75f;

        public float MovementSpeed => movementSpeed;
        public float StoppingDistance => stoppingDistance;
        public float InteractionDistance => interactionDistance;
    }
}
