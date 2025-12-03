using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Scroll : Item, IUsable, ISellable
    {
        public int Price { get; private set; }
        public string Effect { get; private set; }

        public Scroll(string name, string description, int price, string effect) : base(name, description)
        {
            Price = price;
            Effect = effect;
        }

        public void Use(Character user)
        {
            Console.WriteLine($"{Name} использован! Эффект: {Effect}");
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
            Console.WriteLine($"Эффект при использовании: {Effect}");
        }
    }
}
