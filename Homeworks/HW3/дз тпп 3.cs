using System;
using System.Collections.Generic;

public class Character
{
    private string name;
    private int hp;
    private int power;


    public static int count = 0;

    public string Name => name;

    public int Hp => hp;

    public Character(string name, int hp, int power)
    {
    
    
      if (!IsValidStats(hp, power))
         throw new ArgumentException("iNCORRECT VALUES");

      this.name = name;
      this.hp = hp;
      this.power = power;
      count++;
    }

    public void TakeDamage(int damage)
    {
     hp -= damage;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }

    public static int HowMany() 
    {
        return count;
    }

    public override string ToString()       
    {
        return $"{name} : {hp}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is Character other)
            return name == other.name;
            return false;
    }

    public override int GetHashCode()
    {
        return name.GetHashCode();
    }
}





public class Player : Character
{
    public Player(int name, int hp, int power);

    public override void Attack(Character target)
    {
        Console.WriteLine($"{Name} атакует {target.Name}");
        target.TakeDamage(Power);
    }
    
    private GetPower()
    {
        return 10;
    }
}

public class Enemy : Character
{
    public Player(int name, int hp, int power);

    public override void Sttack(Character target)
    {
        Console.WriteLine($"{Name} атакует {target.Name}");
        target.TakeDamage(Power);
    }

    private GetPower()
    {
        return 10;
    }
}

class Program
{
    static void Main()
    {
        List<Character> characters = new List<Character>
        {
            new Player("Игрок", 10, 3),
            new Enemy("Враг", 8, 2)
        };

        Character Player = characters [0];
        Character Enemy = characters [1];

        foreach (var c in characters)
            Console.WriteLine($"Создан персонаж: {c}");

        Console.WriteLine("бой!");

        while (player.IsAlive() && enemy.IsAlive())
        {
            player.Attack(enemy);

            if (enemy.IsAlive())
                break;

            enemy.Attack(player);
        }

        if (enemy.IsAlive())
        {   
            Console.WriteLine($"{player.Name} побежден");
        }
        else
        {
            Console.WriteLine($"{enemy.Name} побежден!");
        }
    }
}