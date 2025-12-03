using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООП3
{
    internal class Inventory
    {
        private List<Item> items;
        public int MaxCapacity { get; private set; }
        public int CurrentCount => items.Count;

        public Inventory(int maxCapacity)
        {
            MaxCapacity = maxCapacity;
            items = new List<Item>();
        }

        public bool Add(Item newItem)
        {
            if (newItem is IStackable stackableNewItem)
            {
                foreach (var existingItem in items)
                {
                    if (existingItem is IStackable stackableExisting &&
                        existingItem.GetType() == newItem.GetType() &&
                        existingItem.Name == newItem.Name)
                    {
                        for (int i = 0; i < ((IStackable)newItem).Count; i++)
                        {
                            stackableExisting.AddOne();
                        }
                        Console.WriteLine($"{newItem.Name} добавлен к существующему стаку. Теперь: {stackableExisting.Count}");
                        return true;
                    }
                }
            }

            if (items.Count >= MaxCapacity)
            {
                Console.WriteLine("Инвентарь полон! Нельзя добавить предмет.");
                return false;
            }

            items.Add(newItem);
            Console.WriteLine($"{newItem.Name} добавлен в инвентарь.");
            return true;
        }

        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine($"Неверный индекс: {index}. Инвентарь содержит {items.Count} предметов.");
                return false;
            }

            Item removedItem = items[index];
            items.RemoveAt(index);
            Console.WriteLine($"{removedItem.Name} удален из инвентаря.");
            return true;
        }

        public void RemoveOneFromStack(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine($"Неверный индекс: {index}. Инвентарь содержит {items.Count} предметов.");
                return;
            }

            var item = items[index];
            if (item is IStackable stackableItem)
            {
                stackableItem.RemoveOne();
                Console.WriteLine($"Удален один {item.Name}. Осталось: {stackableItem.Count}");

                if (stackableItem.Count <= 0)
                {
                    items.RemoveAt(index);
                    Console.WriteLine($"{item.Name} полностью удален из инвентаря.");
                }
            }
            else
            {
                items.RemoveAt(index);
                Console.WriteLine($"{item.Name} удален из инвентаря.");
            }
        }

        public Item GetItem(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine($"Неверный индекс: {index}. Инвентарь содержит {items.Count} предметов.");
                return null;
            }

            return items[index];
        }

        public void ShowInventory()
        {
            Console.WriteLine("=== ИНВЕНТАРЬ ===");
            if (items.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст");
            }
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    Console.Write($"[{i}] ");
                    items[i].ShowInfo();
                }
            }
            Console.WriteLine($"Свободно мест: {MaxCapacity - items.Count}/{MaxCapacity}");
        }
    }
}
