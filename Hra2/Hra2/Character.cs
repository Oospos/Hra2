using System;
using System.Collections.Generic;

namespace Hra2;


public abstract class Character : Entity
{
    
    public int Level { get; set; }

   
    
    public virtual void TakeDamage(int amount)
    {
        Health -= (amount - Defense);
        if (Health <= 0)
        {
            Health = 0;
        }
    }
    
    
    public Character(string name, int level, int maxHealth, int health, int baseDamage, int defense, int speed,
        int money, bool isAlive)
        : base(name, maxHealth, health, baseDamage, money, defense, speed, isAlive)
    {
        Level = level;
        Name = name;
        MaxHealth = maxHealth;
        Health = health;
        Defense = defense;
        Speed = speed;
        Money = money;
        
    }
}