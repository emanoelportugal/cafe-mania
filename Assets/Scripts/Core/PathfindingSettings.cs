using UnityEngine;

namespace CafeGame.Core
{
    [CreateAssetMenu(menuName = "Cafe Game/Settings/Pathfinding Settings")]
    public sealed class PathfindingSettings : ScriptableObject
    {
        [SerializeField] private Vector2 worldMin = new(-7.5f, -4.5f);
        [SerializeField] private Vector2 worldMax = new(7.5f, 4.5f);
        [Min(0.1f)] [SerializeField] private float cellSize = 0.25f;
        [Min(0f)] [SerializeField] private float agentRadius = 0.22f;
        [SerializeField] private LayerMask obstacleLayer;

        public Vector2 WorldMin => worldMin;
        public Vector2 WorldMax => worldMax;
        public float CellSize => cellSize;
        public float AgentRadius => agentRadius;
        public LayerMask ObstacleLayer => obstacleLayer;
    }
}
