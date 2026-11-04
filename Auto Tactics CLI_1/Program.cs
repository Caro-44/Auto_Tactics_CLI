using Auto_Tactics_CLI_1;

Unit warrior = new Unit("Guerrero", 12, 4);
Console.WriteLine($"{warrior.Name}: {warrior.Health} de vida.");

Unit archer = new Unit("Arquero", 6, 2);
Console.WriteLine($"{archer.Name}: {archer.Health} de vida.");

Unit mago = new Unit("Mago", 8, 10);
Console.WriteLine($"{mago.Name}: {mago.Health} de vida.");

archer.TakeDamage(warrior.Damage);
Console.WriteLine($"{archer.Name}: {archer.Health} de vida");

archer.TakeDamage(warrior.Damage);
Console.WriteLine($"{archer.Name}: {archer.Health} de vida");
 
Console.WriteLine(warrior.Health);
Console.WriteLine(archer.Health);