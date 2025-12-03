using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Character
    {
        public string Name { get;private set; }
        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; private set; }
        public int MaxEnergy { get; private set; }
        public int CurrentEnergy { get; private set; }
        public int Gold {  get; private set; }
        public Weapon EquippedWeapon { get; private set; }
        public Armor EquippedArmor { get; private set; }
        public Item EquippedRing { get; private set; }

        public Character(string name, int maxHealth, int maxEnergy, int startingGold=0)

        {
            Name = name;
            CurrentHealth = maxHealth;
            CurrentEnergy = maxEnergy;
            MaxHealth = maxHealth;
            MaxEnergy = maxEnergy;
            Gold = startingGold;
        }
        public void AddHealth(int value)
        {
            CurrentHealth += value;
            if (CurrentHealth > MaxHealth)
            {
                CurrentEnergy = MaxHealth;
            }
            else if (CurrentHealth < 0)
            {
                CurrentEnergy = 0;
            }
        }

        public void AddEnergy(int value)
        {
            CurrentEnergy += value;
            if (CurrentEnergy > MaxEnergy)
            {
                CurrentEnergy = MaxEnergy;
            }
            else if (CurrentEnergy < 0)
            {
                CurrentEnergy = 0;
            }
        }
        public void AddGold(int value)
        {
            Gold += value;
            if (Gold < 0)
            {
                Gold = 0;
            }
        }

        public void EquipWeapon(Weapon weapon)
        {
            EquippedWeapon = weapon;
        }

        public void EquipArmor( Armor armor )
        {
            EquippedArmor = armor;
        }
        public void EquipRing(Item ring)
        {
            EquippedRing = ring;
        }

        public void UnequipWeapon(Weapon weapon)
        {
            EquippedWeapon = null;
        }

        public void UnequipArmor(Armor armor)
        {
            EquippedArmor = null;
        }
        public void UnequipRing()
        {
            EquippedRing = null;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"=== Информация о персонаже ===");
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Здоровье: {CurrentHealth}/{MaxHealth}");
            Console.WriteLine($"Энергия: {CurrentEnergy}/{MaxEnergy}");
            Console.WriteLine($"Золото: {Gold}");
            string weaponName;
            if (EquippedWeapon != null)
            {
                weaponName = EquippedWeapon.Name;
            }
            else
            {
                weaponName = "нет";
            }
            Console.WriteLine($"Оружие: {weaponName}");

            string armorName;
            if (EquippedArmor != null)
            {
                armorName = EquippedArmor.Name;
            }
            else
            {
                armorName = "нет";
            }
            Console.WriteLine($"Броня: {armorName}");

            string ringName;
            if (EquippedRing != null)
            {
                ringName = EquippedRing.Name;
            }
            else
            {
                ringName = "нет";
            }
            Console.WriteLine($"Кольцо: {ringName}");
        }


    }
}
