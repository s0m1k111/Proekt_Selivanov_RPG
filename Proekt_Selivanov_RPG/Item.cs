public class Item
{
    public string Name { get; set; }
    public string Opisaniye { get; set; }
    public int Price { get; set; }
    public string Effect { get; set; }

    public Item(string name, string opisaniye, int price, string effect)
    {
        Name = name;
        Opisaniye = opisaniye;
        Price = price;
        Effect = effect;
    }
}