
public class Player
{
    public int Gold {get; private set;}

    public Player(int Gold)
    {
        Gold = 0;
    }
    
    public void Earn(int amount)
    {
        Gold += amount;
    }
}