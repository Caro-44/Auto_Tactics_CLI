namespace Auto_Tactics_CLI;

public abstract class Unit
{
    public string Name { get; }
    public int Damage { get; }
    public int Stars { get; }
    public int Cost { get; }
    public int maxHealth { get; }
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;

    protected Unit(string name, int baseHealth, int baseDamage, int cost, int stars)
    {
        Name = name;
        Cost = cost;
        Stars = stars;
        maxHealth = ApplyStars(baseHealth);
        Health = maxHealth;
        Damage = ApplyStars(baseDamage);
    }

    public abstract bool CanAttackFrom(int position);

    public void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }
    
    public void Restore()
    {
        Health = maxHealth;
    }

    public List<Unit> Attack(Army enemies)
    {
        List<Unit> targets = new List<Unit>();
        List<Unit> aliveEnemies = enemies.GetAliveUnits();
        if (aliveEnemies.Count > 0)
        {
            targets.Add(aliveEnemies[0]);
        }

        foreach (Unit target in targets)
        {
            target.TakeDamage(Damage);
        }

        return targets;
    }

    public override string ToString()
    {
        return $"{Name} {Stars}★";
    }

    private int ApplyStars(int baseValue)
    {
        if (Stars == 2)
        {
            return (int)(baseValue * 1.5);
        }

        return baseValue;
    }
}