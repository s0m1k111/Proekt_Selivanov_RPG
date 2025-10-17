public class Shop
{
    private List<Item> items;

    public Shop()
    {
        items = new List<Item>
        {
            new Item("Зелье здоровья", "Восстанавливает 50 HP", 25, "health"),
            new Item("Зелье маны", "Восстанавливает 50 маны", 30, "mana"),
            new Item("Стальной меч", "+15 к урону", 100, "damage"),
            new Item("Посох мага", "+25 к урону", 150, "damage"),
            new Item("Кольцо силы", "+10 к максимальному HP", 80, "maxhp"),
            new Item("Амулет мудрости", "+20 к максимальной мане", 70, "maxmana"),
            new Item("Эликсир силы", "Повышает уровень на 1", 500, "lvl")
        };
    }

    public void PokazItem(Player player)
    {
        Console.WriteLine("МАГАЗИН");
        Console.WriteLine($"Ваши деньги: {player.Money} монет");

        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i].Name} - {items[i].Price} монет");
            Console.WriteLine($"   {items[i].Opisaniye}");
        }
        Console.WriteLine("0. Выйти из магазина");
        Console.WriteLine();
    }

    public void Proverka(Player player, int cifra)
    {
        if (cifra < 1 || cifra > items.Count)
        {
            Console.WriteLine("Неверный выбор, как можно не то поставить? Ты чё болеешь лишкой?");
            return;
        }

        Item item = items[cifra - 1];

        if (player.Money >= item.Price)
        {
            player.Money -= item.Price;
            Effect_ot_predmeta(player, item);
            Console.WriteLine($"Вы купили {item.Name}");
        }
        else
        {
            Console.WriteLine("Недостаточно денег. мы кредиты не выдаём, сорри, и благотворительностью не занимаемся.");
        }
    }

    private void Effect_ot_predmeta(Player player, Item item)
    {
        switch (item.Effect)
        {
            case "health":
                player.Hp = Math.Min(player.Hp + 50, player.MaxHp);
                break;
            case "mana":
                player.Mana = Math.Min(player.Mana + 50, player.MaxMana);
                break;
            case "damage":
                player.Damage += (player.Class == "Маг") ? 25 : 15;
                break;
            case "maxhp":
                player.MaxHp += 10;
                player.Hp += 10;
                break;
            case "maxmana":
                player.MaxMana += 20;
                player.Mana += 20;
                break;
            case "lvl":
                player.LvlUp();
                break;
        }
    }
}