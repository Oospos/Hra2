using System;
using System.Security.Cryptography;

namespace Hra2;

public class Zlodej: Character
{
    public Zlodej(string name)
        : base(name, 0, 100, 100, 40, 5, 80, 100, true){}
    public override void TakeDamage(int amount)
    {

        if (RandomNumberGenerator.GetInt32(1, 5) == 3)
        {
            Console.WriteLine("Uhnul jsi útok protivníka");
            return;
        }
        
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
}