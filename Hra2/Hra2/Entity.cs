

using System;
using System.Security.Cryptography;

namespace Hra2;

public class Entity : IAttackable
{
    public string Name { get;set; }
    
    
    public int baseDamage { get; set; }
    
    
    public int Defense  { get; set; }
    
    
    public int Speed { get; set; }   //Určuje kdo útočí první
    

    public int MaxHealth { get; set; } 
    
    
    public int Health { get; set; } 
    
    
    public int Money { get; set; } 
    
    
    
    public bool IsAlive

     {
        get{return Health > 0;}
        set {}
    }
    
    
    public virtual void TakeDamage(int amount)
    {
        if ((amount - Defense) < 1)
        {
            Health -= 1;
        }
        else
        {
            Health -= (amount - Defense);
        }
        
        if (Health <= 0)
        {
            Health = 0;
        }
        }

    public int CriticalHit = 1;
    public virtual int Attack(IAttackable target)
    {
        if (RandomNumberGenerator.GetInt32(1, 20)==4)
        {   
            Console.WriteLine("Trefil jsi " + CriticalHit + ". kritický útok za sebou");
            CriticalHit++;
        }
        else
        {
            CriticalHit = 1;
        }
        int damage = baseDamage*CriticalHit;
        target.TakeDamage(damage);
        return damage;
    }
    


    public Entity(string Name, int MaxHealth, int Health, int baseDamage, int Money, int Defense, int Speed, bool IsAlive)
    {
        this.Name = Name;
        this.MaxHealth = MaxHealth;
        this.Health = Health;
        this.baseDamage = baseDamage; 
        this.Money = Money;
        this.Defense = Defense;
        this.Speed = Speed;
        this.IsAlive = IsAlive;
    }
    
    
    
    
    
    
}
