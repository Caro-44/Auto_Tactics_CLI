namespace Auto_Tactics_CLI;
public class BattleEvent
{
    public Unit Attacker { get; }
    public List<Unit> Targets { get; }
    public int Damage { get; }
    public bool Blocked { get; }
 
    public BattleEvent(Unit attacker, List<Unit> targets, int damage, bool blocked)
    {
        Attacker = attacker;
        Targets = targets;
        Damage = damage;
        Blocked = blocked;
    }
}