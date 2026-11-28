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

/* Sexta parte de SHOP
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

*/

/* Sexta Parte Completa
ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();
Player player = new Player();
Shop shop = new Shop();
Army wave = waves[0];

player.Earn(3);
shop.Refresh();

bool battleStarted = false;
while (!battleStarted)
{
    view.ShowPreparation(player, shop, wave, 1, waves.Count);
    char action = view.AskAction();

    switch (action)
    {
        case 'C':
            int slot = view.AskPosition("Espacio de la tienda", shop.OfferCount);
            if (!shop.TryBuy(slot, player))
            {
                view.ShowMessage("No se pudo comprar: espacio vacío, fila llena u oro insuficiente.");
            }
            break;

        case 'V':
            if (player.Army.Count == 0)
            {
                view.ShowMessage("No tienes unidades para vender.");
            }
            else
            {
                int position = view.AskPosition("Posición de la unidad a vender", player.Army.Count);
                shop.Sell(position, player);
            }
            break;

        case 'M':
            if (player.Army.Count < 2)
            {
                view.ShowMessage("Necesitas al menos dos unidades para moverlas.");
            }
            else
            {
                int first = view.AskPosition("Primera posición", player.Army.Count);
                int second = view.AskPosition("Segunda posición", player.Army.Count);
                player.Army.Swap(first, second);
            }
            break;

        case 'R':
            if (!shop.TryReroll(player))
            {
                view.ShowMessage("No tienes oro suficiente para renovar la tienda.");
            }
            break;

        case 'B':
            if (player.Army.Count == 0)
            {
                view.ShowMessage("No puedes iniciar la batalla con la fila vacía.");
            }
            else
            {
                battleStarted = true;
            }
            break;
    }
}

Battle battle = new Battle(player.Army, wave);
view.ShowMessage("¡Comienza el combate!");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}
view.ShowResult(battle);

*/

// Séptima parte ("Yo hago")

Game game = new Game();
game.Run();