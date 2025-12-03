using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Weapon: Item, IEquipable
    {
        public int Damage { get; private set; }

        public Weapon(string name, string description, int damage) : base(name, description)
        {
            Damage = damage;
        }

        public void Equip(Character user)
        {
            user.EquipWeapon(this);
            Console.WriteLine($"{Name} экипировано!");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Урон: {Damage}");
        }
    }
}
