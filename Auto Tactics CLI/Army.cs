namespace Auto_Tactics_CLI;

public class Army
{
    private List<Unit> units = new List<Unit>();

    public int Capacity { get; }
    public int Count => units.Count;
    public bool IsFull => units.Count >= Capacity;
    public bool IsDefeated => GetAliveUnits().Count == 0;

    public Army(int capacity)
    {
        Capacity = capacity;
    }

    public bool TryAdd(Unit unit)
    {
        if (IsFull) return false;

        units.Add(unit);
        return true;
    }

    public Unit RemoveAt(int position)
    {
        Unit removed = units[position];
        units.RemoveAt(position);
        return removed;
    }

    public Unit GetUnit(int position)
    {
        return units[position];
    }

    public int GetPosition(Unit unit)
    {
        return units.IndexOf(unit);
    }

    public void Swap(int first, int second)
    {
        Unit tmp = units[first];
        units[first] = units[second];
        units[second] = tmp;
    }

    public List<Unit> GetAliveUnits()
    {
        List<Unit> aliveUnits = new List<Unit>();

        foreach (Unit u in units)
        {
            if (u.IsAlive)
            {
                aliveUnits.Add(u);
            }
        }

        return aliveUnits;
    }

    public int GetCombatPosition(Unit unit)
    {
        return GetAliveUnits().IndexOf(unit);
    }
public void RestoreAll()
{
    foreach (Unit unit in units)
    {
        unit.Restore();
    }
}
}

