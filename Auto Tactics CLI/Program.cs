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

Console.WriteLine(" ");
Console.WriteLine("DUELO DE COMBATE.");

Unit Warrior = new Unit("Guerrero", 12, 4);
Unit Archer = new Unit("Arquero", 6, 2);

Unit Attacker = Warrior;
Unit Defender =  Archer;
int Turn = 1;

while (Attacker.IsAlive && Defender.IsAlive)
{
    Defender.TakeDamage(Attacker.Damage);
    Console.WriteLine($"Turno: {Turn} | {Attacker.Name} ataca a {Defender.Name}: -{Attacker.Damage}, la vida restante es:  {Defender.Health}/{Defender.maxHealth}");

    Unit temporary = Attacker;
    Attacker = Defender;
    Defender = temporary;
    Turn++;
}

if (Warrior.IsAlive)
{
    Console.WriteLine($"El ganador es: {Warrior.Name}");
}

else if (Archer.IsAlive)
    {
        Console.WriteLine($"El ganador es: {Archer.Name}");
    }

else
{
    Console.WriteLine("El combate ha quedado en empate.");
}

Console.WriteLine(" ");
Console.WriteLine("PRUEBA ECONOMÍA.");

Player player = new Player(3);

Console.WriteLine($"Oro: {player.Gold}");

bool primerGasto = player.TrySpend(2);
if (primerGasto)
{
    Console.WriteLine($"Gastar 2: Aceptado. Oro restante: {player.Gold}");
}
else
{
    Console.WriteLine($"Gastar 2 Rechazado. Oro restante: {player.Gold}");
}

bool segundoGasto = player.TrySpend(2);
if (segundoGasto)
{
    Console.WriteLine($"Gastar 2: Aceptado. Oro restante: {player.Gold}");
}
else
{
    Console.WriteLine($"Gastar 2 Rechazado. Oro restante: {player.Gold}");
}