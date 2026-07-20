using System;
using System.Collections.Generic;
using CafeGame.Utilities;
using UnityEngine;

namespace CafeGame.Core
{
    public sealed class GridPathfinder : MonoBehaviour, IPathfinder
    {
        [SerializeField] private PathfindingSettings settings;
        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left,
            new(1, 1), new(1, -1), new(-1, -1), new(-1, 1)
        };

        public IReadOnlyList<Vector2> FindPath(Vector2 start, Vector2 destination)
        {
            Vector2Int startCell = WorldToCell(start);
            Vector2Int targetCell = FindNearestWalkable(WorldToCell(destination));
            var open = new MinPriorityQueue<Vector2Int>();
            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            var cost = new Dictionary<Vector2Int, float> { [startCell] = 0f };
            open.Enqueue(startCell, 0f);

            while (open.Count > 0)
            {
                Vector2Int current = open.Dequeue();
                if (current == targetCell)
                    return BuildPath(cameFrom, current, destination);

                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int next = current + direction;
                    if (!IsWalkable(next) || IsDiagonalBlocked(current, direction))
                        continue;

                    float nextCost = cost[current] + direction.magnitude;
                    if (cost.TryGetValue(next, out float knownCost) && nextCost >= knownCost)
                        continue;

                    cost[next] = nextCost;
                    cameFrom[next] = current;
                    open.Enqueue(next, nextCost + Vector2Int.Distance(next, targetCell));
                }
            }

            return Array.Empty<Vector2>();
        }

        private IReadOnlyList<Vector2> BuildPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int current, Vector2 destination)
        {
            var path = new List<Vector2> { CellToWorld(current) };
            while (cameFrom.TryGetValue(current, out Vector2Int previous))
            {
                current = previous;
                path.Add(CellToWorld(current));
            }
            path.Reverse();
            if (path.Count > 0) path.RemoveAt(0);
            if (IsWorldPointWalkable(destination)) path.Add(destination);
            return Simplify(path);
        }

        private List<Vector2> Simplify(IReadOnlyList<Vector2> path)
        {
            var result = new List<Vector2>();
            Vector2? direction = null;
            for (int i = 0; i < path.Count; i++)
            {
                Vector2 nextDirection = i + 1 < path.Count ? (path[i + 1] - path[i]).normalized : Vector2.zero;
                if (direction.HasValue && Vector2.Dot(direction.Value, nextDirection) < 0.999f)
                    result.Add(path[i]);
                direction = nextDirection;
            }
            if (path.Count > 0) result.Add(path[^1]);
            return result;
        }

        private Vector2Int FindNearestWalkable(Vector2Int cell)
        {
            if (IsWalkable(cell)) return cell;
            for (int radius = 1; radius <= 8; radius++)
                for (int x = -radius; x <= radius; x++)
                    for (int y = -radius; y <= radius; y++)
                    {
                        Vector2Int candidate = cell + new Vector2Int(x, y);
                        if (IsWalkable(candidate)) return candidate;
                    }
            return cell;
        }

        private bool IsDiagonalBlocked(Vector2Int cell, Vector2Int direction) =>
            direction.x != 0 && direction.y != 0 &&
            (!IsWalkable(cell + new Vector2Int(direction.x, 0)) || !IsWalkable(cell + new Vector2Int(0, direction.y)));

        private bool IsWalkable(Vector2Int cell)
        {
            Vector2 point = CellToWorld(cell);
            return point.x >= settings.WorldMin.x && point.y >= settings.WorldMin.y &&
                   point.x <= settings.WorldMax.x && point.y <= settings.WorldMax.y &&
                   IsWorldPointWalkable(point);
        }

        private bool IsWorldPointWalkable(Vector2 point) =>
            Physics2D.OverlapCircle(point, settings.AgentRadius, settings.ObstacleLayer) == null;

        private Vector2Int WorldToCell(Vector2 point) => new(
            Mathf.RoundToInt((point.x - settings.WorldMin.x) / settings.CellSize),
            Mathf.RoundToInt((point.y - settings.WorldMin.y) / settings.CellSize));

        private Vector2 CellToWorld(Vector2Int cell) => settings.WorldMin + new Vector2(cell.x, cell.y) * settings.CellSize;
    }
}
