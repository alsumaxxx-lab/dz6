using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Food : Item, IUsable, IStackable
    {
        public int EnergyAmount { get; private set; }
        public int Count { get; private set; }

        public Food(string name, string description, int energyAmount, int count = 1) : base(name, description)
        {
            EnergyAmount = energyAmount;
            Count = count;
        }

        public void Use(Character user)
        {
            if (Count > 0)
            {
                user.AddEnergy(EnergyAmount);
                Console.WriteLine($"{Name} использовано! Восстановлено {EnergyAmount} энергии.");
                RemoveOne();
            }
        }

        public void AddOne()
        {
            Count++;
        }

        public void RemoveOne()
        {
            Count--;
            if (Count < 0) Count = 0;
        }

        public override void ShowInfo()
        {
            Console.Write($"{Name} x{Count} - {Description}");
            Console.WriteLine($" (Восстанавливает энергию: {EnergyAmount})");
        }
    }
}
