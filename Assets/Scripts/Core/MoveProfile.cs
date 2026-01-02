using System.Collections.Generic;
using UnityEngine;

namespace RogueChess.Core
{
    [System.Serializable]
    public class MoveProfile
    {
        [Tooltip("Offsets expressed as chess-inspired moves relative to the current position.")]
        public List<Vector2Int> StepOffsets = new() { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

        [Tooltip("If true, offsets are applied repeatedly until blocked (useful for rook/bishop style).")]
        public bool RepeatOffsets;

        public IEnumerable<Vector2Int> GetReachable(Vector2Int origin, int maxDistance, System.Func<Vector2Int, bool> isBlocked)
        {
            if (StepOffsets == null || StepOffsets.Count == 0)
            {
                yield break;
            }

            foreach (var offset in StepOffsets)
            {
                if (RepeatOffsets)
                {
                    var distance = 1;
                    var cursor = origin + offset;
                    while (distance <= maxDistance && !isBlocked(cursor))
                    {
                        yield return cursor;
                        cursor += offset;
                        distance++;
                    }
                }
                else
                {
                    var candidate = origin + offset;
                    if (!isBlocked(candidate))
                    {
                        yield return candidate;
                    }
                }
            }
        }
    }
}
