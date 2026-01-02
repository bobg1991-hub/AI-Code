using System;

namespace RogueChess.Core
{
    [Serializable]
    public class PieceStats
    {
        public int MaxHealth = 10;
        public int CurrentHealth = 10;
        public int Attack = 2;
        public int Defense = 1;
        public int Speed = 3;

        public bool IsAlive => CurrentHealth > 0;

        public void Reset()
        {
            CurrentHealth = MaxHealth;
        }

        public void TakeDamage(int amount)
        {
            var mitigated = Math.Max(0, amount - Defense);
            CurrentHealth = Math.Max(0, CurrentHealth - mitigated);
        }

        public void Heal(int amount)
        {
            CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
        }
    }
}
