using System;
using UnityEngine;

namespace RogueChess.Core
{
    [Serializable]
    public abstract class Ability
    {
        public string Name = "Ability";
        public int Range = 1;

        [TextArea]
        public string Description;

        public abstract void Execute(AbilityContext context);
    }

    public class AbilityContext
    {
        public ChessPiece User { get; }
        public ChessPiece Target { get; }
        public Vector2Int TargetPosition { get; }

        public AbilityContext(ChessPiece user, ChessPiece target, Vector2Int targetPosition)
        {
            User = user;
            Target = target;
            TargetPosition = targetPosition;
        }
    }
}
