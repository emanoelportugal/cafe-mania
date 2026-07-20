using System.Collections.Generic;
using UnityEngine;

namespace CafeGame.Core
{
    public interface IPathfinder
    {
        IReadOnlyList<Vector2> FindPath(Vector2 start, Vector2 destination);
    }
}
