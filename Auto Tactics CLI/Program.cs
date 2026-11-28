using Auto_Tactics_CLI;

/* Quinta Parte
ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Warrior (1));
player.Army.TryAdd(new Archer(1));

Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 2");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);

*/

/* Sexta Parte

ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();
 
// Fila a propósito: el Guerrero detrás del Arquero.
Player player = new Player();
player.Army.TryAdd(new Archer(1));
player.Army.TryAdd(new Warrior(1));
 
// La interpolación usa ToString: la unidad se convierte en texto sin ayuda de la vista.
view.ShowMessage($"Tu primera unidad: {player.Army.GetUnit(0)}");
 
Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 1");
 
while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}
view.ShowResult(battle);

*/

// Sexta parte de SHOP
ConsoleView view = new ConsoleView();
Player player = new Player();
Shop shop = new Shop();
player.Earn(3);
shop.Refresh();

view.ShowMessage($"Oro: {player.Gold} | Fila: {player.Army.Count}/{player.Army.Capacity}");
Unit? offer = shop.GetOffer(0);
bool bought = shop.TryBuy(0, player);
view.ShowMessage($"Compré {offer}: {bought} | Oro: {player.Gold} | Fila: {player.Army.Count}/{player.Army.Capacity}");

bool boughtAgain = shop.TryBuy(0, player);
view.ShowMessage($"Mismo espacio otra vez: {boughtAgain} | Oro: {player.Gold}");

shop.Sell(0, player);
view.ShowMessage($"Vendí la unidad | Oro: {player.Gold} | Fila: {player.Army.Count}/{player.Army.Capacity}");

for (int i = 0; i < 4; i++)
{
    int goldBefore = player.Gold;
    bool rerolled = shop.TryReroll(player);
    view.ShowMessage($"Renovar: {rerolled} | Oro: {goldBefore} → {player.Gold}");
}

player.Earn(20);
shop.Refresh();
shop.TryBuy(0, player);
shop.TryBuy(1, player);
shop.TryBuy(2, player);
shop.Refresh();

int goldFullBefore = player.Gold;
bool boughtFull = shop.TryBuy(0, player);
view.ShowMessage($"Fila llena: {player.Army.Count}/{player.Army.Capacity} | Comprar: {boughtFull} | Oro: {goldFullBefore} → {player.Gold}");

