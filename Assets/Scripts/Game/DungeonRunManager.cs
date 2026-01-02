using System.Collections.Generic;
using RogueChess.Core;
using RogueChess.Map;
using UnityEngine;

namespace RogueChess.Game
{
    public class DungeonRunManager : MonoBehaviour
    {
        [Header("Scene References")]
        public MapGenerator MapGenerator;
        public List<ChessPiece> PlayerPieces = new();
        public List<ChessPiece> EnemyPrefabs = new();

        private readonly List<ChessPiece> _enemies = new();
        private readonly Dictionary<Vector2Int, ChessPiece> _occupancy = new();

        public void Start()
        {
            MapGenerator.Generate();
            SpawnPlayers();
            SpawnEnemies(3);
        }

        public bool IsOccupied(Vector2Int position) => _occupancy.ContainsKey(position);

        public void TryMovePiece(ChessPiece piece, Vector2Int target)
        {
            if (!MapGenerator.IsWalkable(target) || IsOccupied(target))
            {
                Debug.Log($"Blocked move to {target}");
                return;
            }

            if (!piece.CanMoveTo(target, IsOccupied))
            {
                Debug.Log($"{piece.PieceName} cannot move to {target}");
                return;
            }

            _occupancy.Remove(piece.GridPosition);
            piece.MoveTo(target);
            _occupancy[target] = piece;
        }

        public void PerformAttack(ChessPiece attacker, ChessPiece target)
        {
            if (target == null || !target.Stats.IsAlive)
            {
                return;
            }

            attacker.UseAbility(0, target, target.GridPosition);
            if (!target.Stats.IsAlive)
            {
                _occupancy.Remove(target.GridPosition);
                Destroy(target.gameObject);
            }
        }

        private void SpawnPlayers()
        {
            var offset = Vector2Int.zero;
            foreach (var player in PlayerPieces)
            {
                var spawn = MapGenerator.FindSpawn(new Vector2Int(1, 1) + offset);
                PlacePiece(player, spawn);
                offset += Vector2Int.right;
            }
        }

        private void SpawnEnemies(int count)
        {
            var rng = new System.Random();
            for (var i = 0; i < count; i++)
            {
                if (EnemyPrefabs.Count == 0)
                {
                    break;
                }

                var prefab = EnemyPrefabs[rng.Next(EnemyPrefabs.Count)];
                var enemy = Instantiate(prefab);

                var attempts = 0;
                Vector2Int spawnPos;
                do
                {
                    spawnPos = new Vector2Int(rng.Next(MapGenerator.Width), rng.Next(MapGenerator.Height));
                    attempts++;
                } while ((!MapGenerator.IsWalkable(spawnPos) || IsOccupied(spawnPos)) && attempts < 50);

                PlacePiece(enemy, spawnPos);
                _enemies.Add(enemy);
            }
        }

        private void PlacePiece(ChessPiece piece, Vector2Int position)
        {
            piece.Initialize(position);
            piece.MoveTo(position);
            _occupancy[position] = piece;
        }
    }
}
