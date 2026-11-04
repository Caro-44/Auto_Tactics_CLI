namespace Auto_Tactics_CLI_1;

public class Unit
{
    public string Name;
    public int Health;
    public int Damage;

    public Unit(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
        
    }

    public void TakeDamage(int amount)
    {
        Health -= amount;
    }
}