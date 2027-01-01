using Core.Data;
using UnityEngine;

namespace Core.GamePhase
{
    public class EnnemyRuntime
    {
        public EnnemyData Data { get; }
        public int MaxHealth { get; }
        public int Health { get; private set; }
        public int Damage { get; }
        public bool IsDefeated => Health <= 0;

        public EnnemyRuntime(EnnemyData data, int health, int damage)
        {
            Data = data;
            MaxHealth = health;
            Health = health;
            Damage = damage;
        }

        public void TakeDamage(int amount)
        {
            Health = Mathf.Max(0, Health - Mathf.Max(0, amount));
        }
    }
}
