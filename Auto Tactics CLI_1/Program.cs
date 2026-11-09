using Auto_Tactics_CLI_1;

Unit warrior = new Unit("Guerrero", 12, 4);
Console.WriteLine($"{warrior.Name}: {warrior.Health} de vida.");
Unit archer = new Unit("Arquero", 6, 2);
Console.WriteLine($"{archer.Name}: {archer.Health} de vida.");
Unit mago = new Unit("Mago", 8, 10);
Console.WriteLine($"{mago.Name}: {mago.Health} de vida.");

archer.TakeDamage(warrior.Damage);
archer.TakeDamage(warrior.Damage);
Console.WriteLine($"{archer.Name}: {archer.Health} de vida");
Console.WriteLine(archer.IsAlive);

Player jugador = new Player (0);
Console.WriteLine($"El jugador tiene: {jugador.Gold} de oro");
jugador.Earn(10);
Console.WriteLine($"El jugador ha recibido oro. Ahora tiene: {jugador.Gold} de oro");
bool TrySpend = jugador.TrySpend(10);
Console.WriteLine($"El jugador ha gastado. Ahora tiene : {jugador.Gold} de oro");
Console.WriteLine(TrySpend);