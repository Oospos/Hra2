using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Hra2;


class Program
{
   
    static void Main()
    {
        Character player = null;
        string name;
        string overeni = "f" ; //Pomocný string
        int vyber = 0; //Pomocný int
        do
        {
            Console.WriteLine("\nCo je vaše jméno?\n");
            name = Console.ReadLine();
            Console.WriteLine("Chcete si nechat toto jméno? (ano/ne)\n");
            overeni = Console.ReadLine();
            Console.Clear();

        } while (overeni != "ano");

        Console.Clear();
        do
        {
            do{
                Console.Clear();
                
                Console.WriteLine("Vyberte si hrdinu\n\n");
                Console.WriteLine("1)    Rytíř     - HP 200,  Dmg 20, Def 20, Spd 0,  Peníze 100  (Má větší šanci na kritický útok)\n");
                Console.WriteLine("2)    Zloděj    - HP 100,  Dmg 40, Def 5,  Spd 80, Peníze 100  (Má šanci se uhnout útoku)\n");
                Console.WriteLine("3)    Bojovník  - HP 150,  Dmg 30, Def 10, Spd 20, Peníze 100  (Lehce se vyléčí po útoku)\n");
                vyber = int.Parse(Console.ReadLine());
                
                
                switch (vyber)
                {
                    case 1:
                        player = new Rytir(name);
                        Console.WriteLine("Jste Rytíř");
                        break;
                    case 2:
                        player = new Zlodej(name);
                        Console.WriteLine("Jste Zloděj");
                        break;
                    case 3:
                        player = new Bojovnik(name);
                        Console.WriteLine("Jste Bojovník");
                        break;
                    default:
                        Console.WriteLine("Špatně!");
                        overeni = "ne";
                        break;
                }
            } while (overeni == "ne");
            Console.WriteLine("Chcete být tento hrdina? (ano/ne)");
            overeni = Console.ReadLine();
        } while (overeni != "ano");
        
        List<Entity> enemies = new List<Entity>();
        enemies.Add(new Entity("Strom",400,400,1,10,0,0, true));
        enemies.Add(new Entity("Krysa",10,10,10,15,30,10, true));
        enemies.Add(new Entity("Normální chlap",100,100,20,10,10,25, true));
        Entity enemy = enemies[0];
        
        
        
        
        while (player.IsAlive && enemy.IsAlive)
        {
            Console.Clear();
            Console.WriteLine($" \n[{player.Name}]                   [{enemy.Name}]" +
                              $" \nHealth: {player.Health}           Health: {enemy.Health}");
			
            Console.WriteLine("\n1) Útok\n2) Krádež");
            string volba = Console.ReadLine();


            if (player.Speed > enemy.Speed)
            {
                if (volba == "1")
                {
                    player.Attack(enemy);
                    Thread.Sleep(500);
                }

                if (volba == "2")
                {
                    player.Money += enemy.Money;
                    Console.WriteLine("Ukradl jste " + enemy.Money + " peněz");
                    Thread.Sleep(500);
                }
                if (enemy.IsAlive)
                {
                    Console.WriteLine($"\nTah nepřítele {enemy.Name}");
                    Thread.Sleep(500);
                    enemy.Attack(player);
                    Thread.Sleep(500);
                    Console.WriteLine($"Po ubrání jsou vaše životy: {player.Health}");
                    Thread.Sleep(500);
                
                }
            }
            else
            {
                if (enemy.IsAlive)
                {
                    Console.WriteLine($"\nTah nepřítele {enemy.Name}");
                    Thread.Sleep(500);
                    enemy.Attack(player);
                    Thread.Sleep(500);
                    Console.WriteLine($"Po ubrání jsou vaše životy: {player.Health}");
                    Thread.Sleep(500);
                }
                if (volba == "1")
                {
                    player.Attack(enemy);
                    Thread.Sleep(500);
                }
                if (volba == "2")
                {
                    player.Money += enemy.Money;
                    Console.WriteLine("Ukradl jste " + enemy.Money + " peněz");
                    Thread.Sleep(500);
                }
            }
            
            
			
            if (!player.IsAlive)
            {
                Console.WriteLine("Umřel jste! Konec hry...");
                return;
            }
            
        }
        Console.Clear();
        
        Console.WriteLine("Gratuluju, zabil jste " + enemy.Name + ". Zde máte Level Up, užijte si vylepšení");
        player.Level ++;
        player.MaxHealth += System.Convert.ToInt32(player.Level * 10);
        player.baseDamage += System.Convert.ToInt32(player.Level * 5);
        player.Health = player.MaxHealth;
        if (player.Money >= 40)
        {
            Console.WriteLine("Chcete investovat 40 peněz do nejakého vylepšení?\n" +
                              "1) Životy\n" +
                              "2) Útok\n" +
                              "3) Rychlost\n" +
                              "4) Obrana\n");
            vyber = int.Parse(Console.ReadLine());
        }
        else
        {
            vyber = 5;
            Console.WriteLine("Nemáte dostatek peněz na vylepšení");
        }

        switch (vyber)
        
        {
         case 1:
             Console.WriteLine("Životy se vám zvýšily o 10");
             player.MaxHealth += 10;
             player.Money -= 40;
             break;
         case 2:
             Console.WriteLine("Útok se vám zvýšil o 5");
             player.baseDamage += 5;
             player.Money -= 40;
             break;
         case 3:
             Console.WriteLine("Rychlost se vám zvýšila o 10");
             player.Speed += 10;
             player.Money -= 40;
             break;
         case 4:
             Console.WriteLine("Obrana se vám zvýšila o 5");
             player.Defense += 5;
             player.Money -= 40;
             break;
         default:
             Console.WriteLine("Máte smůlu");
             break;
        }
        
        enemy = enemies[1];
        
        while (player.IsAlive && enemy.IsAlive)
        {
            Console.Clear();
            Console.WriteLine($" \n[{player.Name}]                   [{enemy.Name}]" +
                              $" \nHealth: {player.Health}           Health: {enemy.Health}");
			
            Console.WriteLine("\n1) Útok\n2) Krádež");
            string volba = Console.ReadLine();


            if (player.Speed > enemy.Speed)
            {
                if (volba == "1")
                {
                    player.Attack(enemy);
                    Thread.Sleep(500);
                }

                if (volba == "2")
                {
                    player.Money += enemy.Money;
                    Console.WriteLine("Ukradl jste " + enemy.Money + " peněz");
                    Thread.Sleep(500);
                }
                if (enemy.IsAlive)
                {
                    Console.WriteLine($"\nTah nepřítele {enemy.Name}");
                    Thread.Sleep(500);
                    enemy.Attack(player);
                    Thread.Sleep(500);
                    Console.WriteLine($"Po ubrání jsou vaše životy: {player.Health}");
                    Thread.Sleep(500);
                
                }
            }
            else
            {
                if (enemy.IsAlive)
                {
                    Console.WriteLine($"\nTah nepřítele {enemy.Name}");
                    Thread.Sleep(500);
                    enemy.Attack(player);
                    Thread.Sleep(500);
                    Console.WriteLine($"Po ubrání jsou vaše životy: {player.Health}");
                    Thread.Sleep(500);
                }
                if (volba == "1")
                {
                    player.Attack(enemy);
                    Thread.Sleep(500);
                }
                if (volba == "2")
                {
                    player.Money += enemy.Money;
                    Console.WriteLine("Ukradl jste " + enemy.Money + " peněz");
                    Thread.Sleep(500);
                }
            }
            
            
			
            if (!player.IsAlive)
            {
                Console.WriteLine("Umřel jste! Konec hry...");
                return;
            }
            
        }
        Console.Clear();
        
        Console.WriteLine("Gratuluju, zabil jste " + enemy.Name + ". Zde máte Level Up, užijte si vylepšení");
        player.Level ++;
        player.MaxHealth += System.Convert.ToInt32(player.Level * 10);
        player.baseDamage += System.Convert.ToInt32(player.Level * 5);
        player.Health = player.MaxHealth;
        if (player.Money >= 40)
        {
            Console.WriteLine("Chcete investovat 40 peněz do nejakého vylepšení?\n" +
                              "1) Životy\n" +
                              "2) Útok\n" +
                              "3) Rychlost\n" +
                              "4) Obrana\n");
            vyber = int.Parse(Console.ReadLine());
        }
        else
        {
            vyber = 5;
            Console.WriteLine("Nemáte dostatek peněz na vylepšení");
        }

        switch (vyber)
        
        {
         case 1:
             Console.WriteLine("Životy se vám zvýšily o 10");
             player.MaxHealth += 10;
             player.Money -= 40;
             break;
         case 2:
             Console.WriteLine("Útok se vám zvýšil o 5");
             player.baseDamage += 5;
             player.Money -= 40;
             break;
         case 3:
             Console.WriteLine("Rychlost se vám zvýšila o 10");
             player.Speed += 10;
             player.Money -= 40;
             break;
         case 4:
             Console.WriteLine("Obrana se vám zvýšila o 5");
             player.Defense += 5;
             player.Money -= 40;
             break;
         default:
             Console.WriteLine("Máte smůlu");
             break;
        }
        Console.Clear();

        enemy = enemies[2];
        while (player.IsAlive && enemy.IsAlive)
        {
            Console.Clear();
            Console.WriteLine($" \n[{player.Name}]                   [{enemy.Name}]" +
                              $" \nHealth: {player.Health}           Health: {enemy.Health}");
			
            Console.WriteLine("\n1) Útok\n2) Krádež");
            string volba = Console.ReadLine();


            if (player.Speed > enemy.Speed)
            {
                if (volba == "1")
                {
                    player.Attack(enemy);
                    Thread.Sleep(500);
                }

                if (volba == "2")
                {
                    player.Money += enemy.Money;
                    Console.WriteLine("Ukradl jste " + enemy.Money + " peněz");
                    Thread.Sleep(500);
                }
                if (enemy.IsAlive)
                {
                    Console.WriteLine($"\nTah nepřítele {enemy.Name}");
                    Thread.Sleep(500);
                    enemy.Attack(player);
                    Thread.Sleep(500);
                    Console.WriteLine($"Po ubrání jsou vaše životy: {player.Health}");
                    Thread.Sleep(500);
                
                }
            }
            else
            {
                if (enemy.IsAlive)
                {
                    Console.WriteLine($"\nTah nepřítele {enemy.Name}");
                    Thread.Sleep(500);
                    enemy.Attack(player);
                    Thread.Sleep(500);
                    Console.WriteLine($"Po ubrání jsou vaše životy: {player.Health}");
                    Thread.Sleep(500);
                }
                if (volba == "1")
                {
                    player.Attack(enemy);
                    Thread.Sleep(500);
                }
                if (volba == "2")
                {
                    player.Money += enemy.Money;
                    Console.WriteLine("Ukradl jste " + enemy.Money + " peněz");
                    Thread.Sleep(500);
                }
            }
            
            
			
            if (!player.IsAlive)
            {
                Console.WriteLine("Umřel jste! Konec hry...");
                return;
            }
            
        }
        Console.Clear();
        
        Console.WriteLine("Gratuluju, zabil jste " + enemy.Name + ", posledního protivníka, zbohem.");
        
        
        

    }
}