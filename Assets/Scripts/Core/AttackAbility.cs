using UnityEngine;

namespace RogueChess.Core
{
    [System.Serializable]
    public class AttackAbility : Ability
    {
        public int Damage = 2;

        public override void Execute(AbilityContext context)
        {
            if (context.Target == null || !context.Target.Stats.IsAlive)
            {
                Debug.LogWarning($"Attack {Name} failed: no valid target.");
                return;
            }

            context.Target.Stats.TakeDamage(Damage + context.User.Stats.Attack);
            Debug.Log($"{context.User.name} used {Name} on {context.Target.name} for {Damage} damage.");
        }
    }
}
