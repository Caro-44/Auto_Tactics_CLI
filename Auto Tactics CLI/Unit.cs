namespace Auto_Tactics_CLI;

public abstract class Unit
{
    public string Name { get; }
    public int Damage  { get; }
    
    public int Stars { get; }
    public int Cost { get; }
    
    public int maxHealth  { get; }
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;

    protected Unit(string name, int maxHealth, int damage, int stars, int cost)
    {
        Name = name;
        Cost = cost;
        Stars = stars;
        maxHealth = maxHealth;
        Health = maxHealth;
        Damage = damage;
        
    }

    public abstract bool CanAttackFrom(int position);

    public void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }

public List<Unit> Attack(Army enemies)
{
    // Toda unidad golpea al enemigo vivo más cercano (el que está al frente).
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

    int ApplyStars(int baseValue)
    {
        // Una unidad de 2★ tiene ×1.5 de vida y daño, truncado a entero.
        if (Stars == 2)
        {
            return (int)(baseValue * 1.5);
        }

        return baseValue;
    }
}
}