using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class OldBoot: Item, IDiscardable
    {
        public OldBoot(string name, string description) : base(name, description)
        {
        }

        public void Discard()
        {
            Console.WriteLine($"{Name} выброшен!");
        }
    }
}
