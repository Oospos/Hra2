using System;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;

namespace Hra2;

public class Bojovnik: Character
{
    public Bojovnik(string name)
        : base(name, 0, 150, 150, 3000, 10, 20, 100, true){}

    public override int Attack(IAttackable target)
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
        int damage = baseDamage;
        target.TakeDamage(damage);
        Health += System.Convert.ToInt32(damage * 0.2);
        if (Health > MaxHealth){Health = MaxHealth;}
        return damage;
    }
}