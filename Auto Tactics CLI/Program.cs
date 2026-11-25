using Auto_Tactics_CLI;

ConsoleView View = new ConsoleView();
List<Army> Waves = new WaveData().CreateWaves();
 
Player Player = new Player();
Player.Army.TryAdd(new Unit("Guerrero", 12, 4, 1));
Player.Army.TryAdd(new Unit("Arquero", 6, 2, 1));
 
// waves[0] es la oleada 1: la lista empieza en 0.
Battle Battle = new Battle(Player.Army, Waves[0]);
View.ShowMessage("Combate contra la oleada 1 (solo ataca el jugador)");
 
for (int i = 0; i < 4; i++)
{
    BattleEvent battleEvent = Battle.NextTurn();
    View.ShowTurn(Battle, battleEvent);
}

ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Unit("Guerrero", 12, 4, 1));
player.Army.TryAdd(new Unit("Arquero", 6, 2, 1));

// waves[0] es la oleada 1: la lista empieza en 0.
Battle battle = new Battle(player.Army, waves[1]);
view.ShowMessage("Combate contra la oleada 2");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);

//Quinta parte

