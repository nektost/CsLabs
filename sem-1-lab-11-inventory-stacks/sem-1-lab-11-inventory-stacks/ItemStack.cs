using System;
using System.Collections.Generic;

namespace sem_1_lab_11_inventory_stacks
{
    public class ItemStack
    {
        public string ItemName { get; }
        public int Count { get; }

        public ItemStack(string itemName, int count)
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                throw new ArgumentException("Имя предмета не может быть пустым");
            }
            if (count <= 0)
            {
                throw new ArgumentException("Количество должно быть больше нуля");
            }

            ItemName = itemName;
            Count = count;
        }

        public static ItemStack operator +(ItemStack a, ItemStack b)
        {
            if (a.ItemName != b.ItemName)
            {
                throw new InvalidOperationException("Нельзя объединить разные предметы");
            }

            return new ItemStack(a.ItemName, a.Count + b.Count);
        }

        public static bool operator ==(ItemStack a, ItemStack b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;

            return a.ItemName == b.ItemName && a.Count == b.Count;
        }

        public static bool operator !=(ItemStack a, ItemStack b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            return obj is ItemStack stack && this == stack;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ItemName, Count);
        }

        public List<ItemStack> Split(int parts)
        {
            if (parts <= 0)
            {
                throw new ArgumentException("Количество частей должно быть больше нуля");
            }

            List<ItemStack> result = new List<ItemStack>();
            int baseCount = Count / parts;
            int remainder = Count % parts;

            for (int i = 0; i < parts; i++)
            {
                int currentCount = baseCount + (i == 0 ? remainder : 0);
                if (currentCount > 0)
                {
                    result.Add(new ItemStack(ItemName, currentCount));
                }
            }

            return result;
        }

        public override string ToString()
        {
            return $"{ItemName} x{Count}";
        }
    }
}