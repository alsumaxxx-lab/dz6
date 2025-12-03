using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Armor : Item, IEquipable
    {
        public int Defense { get; private set; }

        public Armor(string name, string description, int defense) : base(name, description)
        {
            Defense = defense;
        }

        public void Equip(Character user)
        {
            user.EquipArmor(this);
            Console.WriteLine($"{Name} экипирована!");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Защита: {Defense}");
        }
    }
}
