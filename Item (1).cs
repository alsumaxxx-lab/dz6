using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal abstract class Item
    {
        public string Name { get;protected set; }
        public string Description { get;protected set; }

        protected Item(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"{Name} ({Description})");
        }
    }
}
