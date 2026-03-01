using System;
using System.Buffers.Text;
using System.Security.Cryptography;

namespace Hra2;

public class Rytir: Character
{
    public Rytir(string name)
        : base(name, 0, 200, 200, 20, 20, 0, 100, true){}
    
    public override int Attack(IAttackable target)
    {
        if (RandomNumberGenerator.GetInt32(1, 10)==4)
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
}