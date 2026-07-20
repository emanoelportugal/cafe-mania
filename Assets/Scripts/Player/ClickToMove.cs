using System.Collections.Generic;
using CafeGame.Core;
using UnityEngine;

namespace CafeGame.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class ClickToMove : MonoBehaviour
    {
        [SerializeField] private PlayerSettings settings;
        private readonly List<Vector2> path = new();
        private Rigidbody2D body;
        private IPathfinder pathfinder;
        private int waypointIndex;

        public bool IsMoving => waypointIndex < path.Count;

        private void Awake() => body = GetComponent<Rigidbody2D>();
        public void Initialize(IPathfinder pathService) => pathfinder = pathService;

        public void SetDestination(Vector2 destination)
        {
            path.Clear();
            waypointIndex = 0;
            if (pathfinder == null) return;
            path.AddRange(pathfinder.FindPath(body.position, destination));
        }

        public void Stop()
        {
            path.Clear();
            waypointIndex = 0;
            body.linearVelocity = Vector2.zero;
        }

        private void FixedUpdate()
        {
            if (!IsMoving) return;
            Vector2 target = path[waypointIndex];
            Vector2 next = Vector2.MoveTowards(body.position, target, settings.MovementSpeed * Time.fixedDeltaTime);
            body.MovePosition(next);
            if (Vector2.Distance(next, target) <= settings.StoppingDistance)
                waypointIndex++;
        }
    }
}
