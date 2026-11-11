
public class Player
{
    public int Gold {get; private set;}
    public Player(int gold)
    {
        Gold = gold;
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
}