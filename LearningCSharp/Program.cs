
class Character
{
    public string Name { get; set; }
    public int CurrentHealth { get; set; }
    public int MaxHealth { get; set; }
    public int Damage { get; set; }

    public Character(string name)
    {
        Name = name;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
    }
}

class Mage : Character
{
    public Mage(string name) : base(name)
    {
        MaxHealth = 50;
        Damage = 25;
        CurrentHealth = MaxHealth;
    }
}
class Kight : Character
{
    public Kight(string name) : base(name)
    {
        MaxHealth = 100;
        Damage = 10;
        CurrentHealth = MaxHealth;
    }
}
class Archer : Character
{
    public Archer(string name) : base(name)
    {
        MaxHealth = 75;
        Damage = 15;
        CurrentHealth = MaxHealth;
    }
}

class Program
{
    static void Main(string[] args)
    {
        
        Console.WriteLine("Hello Adventurer, what's your name?");
        string name = Console.ReadLine();
        Console.WriteLine($"Ok {name}, its time to chose a class:");
        string className = "";
        do
        {
            className = Console.ReadLine();
        }
        while (className != "1" && className != "2" && className != "3");

        Character character;
        switch (int.Parse(className))
        {
            case 1:
                character = new Mage(name);
                break;
            case 2:
                character = new Kight(name);
                break;
            case 3:
                character = new Archer(name);
                break;
            default:
                character = new Mage(name);
                break;
        }

        Character enemy;
        var rng = new Random();
        int enemyClass = rng.Next(1, 4);
        switch(enemyClass){
            case 1:
                enemy =  new Mage("Enemy");
                break;
            case 2:
                enemy  = new Kight("Enemy");
                break;
            case 3:
                enemy  = new Archer("Enemy");
                break;
            default:
                enemy = new Kight("Enemy");
                break;
        }

        while (true)
        {
            int target = rng.Next(1, 11);
            Console.Write("Guess a number from 1 to 10: ");
            int guess = int.Parse(Console.ReadLine());
            int diff = Math.Abs(target - guess);
            double accuracy = 1.0 - (diff / 10.0);
            int damage = (int)(character.Damage * accuracy);
            enemy.TakeDamage(damage);
            Console.WriteLine($"The magic number was {target}, so you inflicted {damage} points of damage and left your enemy on {enemy.CurrentHealth}");
            if ( enemy.CurrentHealth <= 0)
            {
                Console.WriteLine("You won!");
                break;
            }
            target = rng.Next(1, 11);
            guess =  rng.Next(1, 11);
            diff = Math.Abs(target - guess);
            accuracy = 1.0 - (diff / 10.0);
            damage = (int)(character.Damage * accuracy);
            character.TakeDamage(damage);
            Console.WriteLine($"Your enemy damaged you {damage} points of damage, leaving you on {character.CurrentHealth}");
    
            if (character.CurrentHealth <= 0)
            {
                Console.WriteLine("You lost!");
                break;
            }
        }


    }
}
