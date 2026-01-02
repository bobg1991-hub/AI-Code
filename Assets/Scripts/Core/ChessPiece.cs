using System.Collections.Generic;
using UnityEngine;

namespace RogueChess.Core
{
    public class ChessPiece : MonoBehaviour
    {
        [Header("Core")]
        public string PieceName = "Piece";
        public PieceStats Stats = new();
        public MoveProfile MoveProfile = new();
        public List<Ability> Abilities = new();
        public Vector2Int GridPosition;

        public void Initialize(Vector2Int spawnPosition)
        {
            GridPosition = spawnPosition;
            Stats.Reset();
        }

        public IEnumerable<Vector2Int> GetReachablePositions(int maxDistance, System.Func<Vector2Int, bool> isBlocked)
        {
            return MoveProfile.GetReachable(GridPosition, maxDistance, isBlocked);
        }

        public bool CanMoveTo(Vector2Int target, System.Func<Vector2Int, bool> isOccupied, int maxDistance = 8)
        {
            foreach (var tile in GetReachablePositions(maxDistance, pos => isOccupied(pos)))
            {
                if (tile == target)
                {
                    return true;
                }
            }

            return false;
        }

        public void MoveTo(Vector2Int target)
        {
            GridPosition = target;
            transform.position = new Vector3(target.x, 0, target.y);
        }

        public void UseAbility(int index, ChessPiece target, Vector2Int targetPos)
        {
            if (index < 0 || index >= Abilities.Count)
            {
                Debug.LogWarning($"{PieceName} tried to use an invalid ability index.");
                return;
            }

            var ability = Abilities[index];
            ability.Execute(new AbilityContext(this, target, targetPos));
        }
    }
}
