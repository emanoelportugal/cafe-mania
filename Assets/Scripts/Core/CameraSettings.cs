using UnityEngine;

namespace CafeGame.Core
{
    [CreateAssetMenu(menuName = "Cafe Game/Settings/Camera Settings")]
    public sealed class CameraSettings : ScriptableObject
    {
        [Min(1f)] [SerializeField] private float orthographicSize = 6f;
        [Min(0f)] [SerializeField] private float followSmoothTime = 0.15f;

        public float OrthographicSize => orthographicSize;
        public float FollowSmoothTime => followSmoothTime;
    }
}
