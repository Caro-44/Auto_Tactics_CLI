
using Auto_Tactics_CLI;

public class Player
{
    private const int ArmyCapacity = 3;
    private const int StartingHealth = 15;

    public int Gold { get; private set; }
    public Army Army { get; }
    public int MaxHealth { get; }
    public int Health { get; private set; }
    public bool IsDefeated => Health == 0;

    public Player()
    {
        Gold = 0;
        Army = new Army(ArmyCapacity);
        Health = StartingHealth;
        MaxHealth = StartingHealth;
    }

    public void Earn(int amount)
    {
        Gold += amount;
    }

    public bool TrySpend(int amount)
    {
        if (amount > Gold)
        {
            return false;
        }

        Gold -= amount;
        return true;
    }

    public void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }
}