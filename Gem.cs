using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Gem: Item, ISellable
    {
        public int Price { get; private set; }

        public Gem(string name, string description, int price) : base(name, description)
        {
            Price = price;
        }

        public void Sell(Character user)
        {
            user.AddGold(Price);
            Console.WriteLine($"{Name} продан за {Price} золота!");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Цена: {Price}");
        }
    }
}
