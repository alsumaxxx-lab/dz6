using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class HealthPotion: Item, IUsable, IStackable
    {
        public int HealAmount {  get;private set; }
        public int Count { get; private set; }

        public HealthPotion(string name, string description, int healAmount, int count = 1): base(name, description)
        {
            HealAmount = healAmount;
            Count = count;
        }

        public void Use(Character user)
        {
            if(Count > 0)
            {
                user.AddHealth(HealAmount);
                Console.WriteLine($"{Name} использовано! Восстановлено {HealAmount} здоровья.");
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
            Console.WriteLine($" (Восстанавливает здоровье: {HealAmount})");
        }

    }
}
