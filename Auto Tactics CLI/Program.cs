using Auto_Tactics_CLI;

ConsoleView  view = new ConsoleView();
Player player = new Player();

player.Army.TryAdd(new Unit ("Guerrero", 12, 12));
player.Army.TryAdd(new Unit ("Archer", 6, 2));
player.Army.TryAdd(new Unit ("Mago", 4, 2));

if (!player.Army.TryAdd(new Unit("Guerrero", 12, 4)))
{
    view.ShowMessage("La fila está llena. El cuarto Guerrero no entra.");
}

view.ShowArmy("Fila Inicial", player.Army);