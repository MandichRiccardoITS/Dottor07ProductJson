using System;

namespace Dottor07ProductJson;
internal class Product
{
    public string name { get; set; }
    public int quantity { get; set; }

    public Product(string name, int quantity)
    {
        this.name = name;
        this.quantity = quantity;
    }

    public override string ToString()
    {
        return $"{name}:{quantity}";
    }
}
