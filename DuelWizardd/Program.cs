using System;

namespace DuelWizard
{
    public class Wizard
    {
        // Field
        public string Name;
        public int Energy;
        public int Damage;

        // Constructor
        public Wizard(string name, int damage)
        {
            Name = name;
            Energy = 100;
            Damage = damage;
        }


        public void Attack(Wizard target)
        {
            target.Energy -= Damage;
            Console.WriteLine($"{Name} menyerang {target.Name} dengan damage {Damage}!");
            Console.WriteLine($"{target.Name} sekarang punya {target.Energy} energi.");
        }
    }
}

namespace DuelWizard
{
    class Program
    {
        static void Main(string[] args)
        {
            Wizard wizard1 = new Wizard("Belfaa", 20);
            Wizard wizard2 = new Wizard("Vscode", 15);

            wizard1.Attack(wizard2);
            wizard2.Attack(wizard1);
        }
    }
}