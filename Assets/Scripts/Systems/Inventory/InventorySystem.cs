using System;
using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    private List<Item> items = new List<Item>();

    public event Action<Item> OnItemAdded;
    public event Action<Item> OnItemRemoved;

    public void AddItem(Item item)
    {
        if (item == null) return;
        items.Add(item);
        OnItemAdded?.Invoke(item);
    }

    public void RemoveItem(Item item)
    {
        if (!items.Contains(item)) return;
        items.Remove(item);
        OnItemRemoved?.Invoke(item);
    }

    public IReadOnlyList<Item> GetItems()
    {
        return new List<Item>(items);
    }

    public bool HasItem(Item item)
    {
        return items.Contains(item);
    }
}
