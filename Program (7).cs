using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Program
    {
        private static Character character;
        private static Inventory inventory;
        static void Main(string[] args)
        {
            InitializeGame();
            GameLoop();
        }

        private static void InitializeGame()
        {
            character = new Character("Рыцарь", 100, 50, 100);
            inventory = new Inventory(10);
            inventory.Add(new HealthPotion("Зелье здоровья", "Малое зелье лечения", 30, 3));
            inventory.Add(new Food("Хлеб", "Вкусный свежий хлеб", 20, 5));
            inventory.Add(new Gem("Алмаз", "Блестящий драгоценный камень", 150));
            inventory.Add(new OldBoot("Старый ботинок", "Неприятно пахнет"));
            inventory.Add(new Weapon("Стальной меч", "Острый боевой меч", 25));
            inventory.Add(new Armor("Латная броня", "Тяжелая металлическая броня", 15));
            inventory.Add(new MagicRing("Кольцо здоровья", "Увеличивает максимальное здоровье", 200, 20));
            inventory.Add(new Scroll("Свиток огня", "Призывает огненный шар", 80, "Наносит урон огнем"));
        }
        private static void GameLoop()
        {
            while (true)
            {
                character.ShowInfo();
                inventory.ShowInventory();
                ShowMenu();
                string input = Console.ReadLine();

                if (input == "0")
                {
                    Console.WriteLine("Выход из игры");
                    break;
                }
                ProcessAction(input);

                Console.WriteLine("\nНажмите любую клавишу для продолжения");
                Console.ReadKey();
                Console.Clear();
            }
        }
        private static void ShowMenu()
        {
            Console.WriteLine("\n=== ВЫБЕРИТЕ ДЕЙСТВИЕ ===");
            Console.WriteLine("1 - Использовать предмет");
            Console.WriteLine("2 - Экипировать предмет");
            Console.WriteLine("3 - Продать предмет");
            Console.WriteLine("4 - Выбросить предмет");
            Console.WriteLine("0 - Выход");
            Console.Write("Ваш выбор: ");
        }

        private static void ProcessAction(string action)
        {
            Console.Write("Введите индекс предмета: ");
            string indexInput = Console.ReadLine();

            if (!int.TryParse(indexInput, out int index))
            {
                Console.WriteLine("Неверный индекс!");
                return;
            }

            Item item = inventory.GetItem(index);
            if (item == null)
            {
                return;
            }

            switch (action)
            {
                case "1":
                    if (item is IUsable usableItem)
                    {
                        usableItem.Use(character);
                        if (item is IStackable)
                        {
                            inventory.RemoveOneFromStack(index);
                        }
                        else
                        {
                            inventory.RemoveAt(index);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя использовать");
                    }
                    break;

                case "2":
                    if (item is IEquipable equipableItem)
                    {
                        equipableItem.Equip(character);
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя экипировать");
                    }
                    break;

                case "3":
                    if (item is ISellable sellableItem)
                    {
                        sellableItem.Sell(character);
                        if (item is IStackable)
                        {
                            inventory.RemoveOneFromStack(index);
                        }
                        else
                        {
                            inventory.RemoveAt(index);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя продать");
                    }
                    break;

                case "4":
                    if (item is IDiscardable discardableItem)
                    {
                        discardableItem.Discard();
                        if (item is IStackable)
                        {
                            inventory.RemoveOneFromStack(index);
                        }
                        else
                        {
                            inventory.RemoveAt(index);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя выбросить");
                    }
                    break;

                default:
                    Console.WriteLine("Неверное действие!");
                    break;
            }
        }


    }
}
