namespace Auto_Tactics_CLI;

public abstract class MeleeUnit : Unit
{
    protected MeleeUnit(string name, int baseHealth, int baseDamage, int cost, int stars)
        : base(name, baseHealth, baseDamage, cost, stars)
    {
    }
 
    public override bool CanAttackFrom(int position)
    {
        // La posición 0 es el frente.
        return position == 0;
    }
}