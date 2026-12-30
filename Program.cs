using CSharpBasics;

//Lesson1.Run();

//Spawn two characters from the Player blueprint
Player hero = new Player("Stiles", 100, 25);
Player enemy = new Player("Shadow Beast", 60, 15);

// Check starting stats
hero.ShowStats();
enemy.ShowStats();
Console.WriteLine();

// Simulate a quick turn-based clash
hero.Attack(enemy);
enemy.Attack(hero);
hero.Attack(enemy);
hero.Attack(enemy);

