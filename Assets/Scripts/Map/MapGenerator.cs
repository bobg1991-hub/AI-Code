using System.Collections.Generic;
using UnityEngine;

namespace RogueChess.Map
{
    public class MapGenerator : MonoBehaviour
    {
        [Min(4)] public int Width = 12;
        [Min(4)] public int Height = 12;
        [Range(0f, 1f)] public float WallDensity = 0.2f;
        public int Seed;

        private readonly Dictionary<Vector2Int, Tile> _tiles = new();

        public IReadOnlyDictionary<Vector2Int, Tile> Tiles => _tiles;

        public void Generate()
        {
            _tiles.Clear();
            var rng = Seed == 0 ? new System.Random() : new System.Random(Seed);

            for (var x = 0; x < Width; x++)
            {
                for (var y = 0; y < Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    var isBorder = x == 0 || y == 0 || x == Width - 1 || y == Height - 1;
                    var type = isBorder || rng.NextDouble() < WallDensity ? TileType.Wall : TileType.Floor;
                    _tiles[pos] = new Tile { Position = pos, Type = type };
                }
            }

            AssignSpecialTiles(rng);
        }

        public bool IsWalkable(Vector2Int position)
        {
            return _tiles.TryGetValue(position, out var tile) && tile.IsWalkable;
        }

        public Vector2Int FindSpawn(Vector2Int preferred)
        {
            if (IsWalkable(preferred))
            {
                _tiles[preferred].Type = TileType.Spawn;
                return preferred;
            }

            foreach (var tile in _tiles.Values)
            {
                if (tile.IsWalkable)
                {
                    tile.Type = TileType.Spawn;
                    return tile.Position;
                }
            }

            return preferred;
        }

        private void AssignSpecialTiles(System.Random rng)
        {
            var spawnPos = FindSpawn(new Vector2Int(1, 1));
            var exitPos = new Vector2Int(Width - 2, Height - 2);
            if (IsWalkable(exitPos))
            {
                _tiles[exitPos].Type = TileType.Exit;
            }
            else
            {
                var walkables = new List<Tile>();
                foreach (var tile in _tiles.Values)
                {
                    if (tile.IsWalkable && tile.Position != spawnPos)
                    {
                        walkables.Add(tile);
                    }
                }

                if (walkables.Count > 0)
                {
                    var fallback = walkables[rng.Next(walkables.Count)];
                    fallback.Type = TileType.Exit;
                }
            }
        }
    }
}
