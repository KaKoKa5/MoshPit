using Core.Data;

namespace Core.GamePhase
{
    public class EnnemyRuntime
    {
        public EnnemyData Data { get; }
        public int MaxHealth { get; }
        public int Health { get; private set; }
        public int Damage { get; }

        public EnnemyRuntime(EnnemyData data, int health, int damage)
        {
            Data = data;
            MaxHealth = health;
            Health = health;
            Damage = damage;
        }
    }
}
