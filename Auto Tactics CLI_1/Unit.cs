namespace Auto_Tactics_CLI_1;

public class Unit
{
    public string Name { get; }
    public int Damage  { get; }
    public int maxHealth  { get; }
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;

    public Unit(string name, int maxHealth, int damage)
    {
        Name = name;
        maxHealth = maxHealth;
        Health = maxHealth;
        Damage = damage;
        
    }

    public void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }
}
