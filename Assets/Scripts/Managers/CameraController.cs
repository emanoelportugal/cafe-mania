using CafeGame.Core;
using UnityEngine;

namespace CafeGame.Managers
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private CameraSettings settings;
        private Vector3 velocity;

        private void Awake() => GetComponent<Camera>().orthographicSize = settings.OrthographicSize;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = new(target.position.x, target.position.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, settings.FollowSmoothTime);
        }
    }
}
