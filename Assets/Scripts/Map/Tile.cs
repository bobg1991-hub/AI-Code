using UnityEngine;

namespace RogueChess.Map
{
    public enum TileType
    {
        Floor,
        Wall,
        Spawn,
        Exit
    }

    [System.Serializable]
    public class Tile
    {
        public Vector2Int Position;
        public TileType Type;

        public bool IsWalkable => Type != TileType.Wall;
    }
}
