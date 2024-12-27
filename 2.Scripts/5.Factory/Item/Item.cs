using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item
{
    public int Id;
    public string ItemName;
    public Sprite Icon;
    public int MaxStackSize = 1;

    public Item(int _Id, string _Name, Sprite _Icon, int maxStack = 1)
    {
        Id = _Id;
        ItemName = _Name;
        Icon = _Icon;
        MaxStackSize = maxStack;
    }
}
