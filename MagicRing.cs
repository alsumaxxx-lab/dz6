using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class MagicRing : Item, IEquipable, ISellable
    {
        public int Price { get; private set; }
        public int BonusHealth { get; private set; }

        public MagicRing(string name, string description, int price, int bonusHealth) : base(name, description)
        {
            Price = price;
            BonusHealth = bonusHealth;
        }

        public void Equip(Character user)
        {
            user.EquipRing(this);
            Console.WriteLine($"{Name} экипировано! Бонус к здоровью: +{BonusHealth}");
        }

        public void Sell(Character user)
        {
            user.AddGold(Price);
            Console.WriteLine($"{Name} продан за {Price} золота!");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Цена продажи: {Price}");
            Console.WriteLine($"Бонус к здоровью: +{BonusHealth}");
        }
    }
}
