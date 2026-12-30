namespace CSharpBasics
{
    public class Player
{
    //Properties (Character Stats)
    public string Name { get; set; }
    public int Health { get; set; }
    public int AttackPower { get; set; }

    //Constructors (runs automatically when you spawn a anew character)
    public Player(string name, int health, int attackPower)
    {
        Name = name;
        Health = health;
        AttackPower = attackPower;
    }

    //Methods (character actions)
    public void ShowStats()
    {
        Console.WriteLine($"[{Name}] HP: {Health} | ATK: {AttackPower}");
    }
    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health <= 0)
        {
            Health = 0;
            Console.WriteLine($"{Name} took {damage} damage and was defeated!");
        }
        else
        {
            Console.WriteLine($"{Name} took {damage} damage! Remaining HP: {Health}");
        }
    }
    public void Attack(Player target)
    {
        Console.WriteLine($"{Name} attacks {target.Name} for {AttackPower} damage!");
        target.TakeDamage(AttackPower);
    }
}
}











