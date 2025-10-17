public class Player
{
    public string Name { get; set; }
    public string Class { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Mana { get; set; }
    public int MaxMana { get; set; }
    public int Damage { get; set; }
    public int Lvl { get; set; }
    public int Money { get; set; }
    public int Expa { get; set; }
    public int ExpaaDlaSledLvla { get; set; }

    public Player(string name, string playerClass)
    {
        Name = name;
        Class = playerClass;
        Lvl = 1;
        Expa = 0;
        ExpaaDlaSledLvla = 100;
        Money = 100;

        if (playerClass == "Воин")
        {
            MaxHp = 150;
            MaxMana = 50;
            Damage = 25;
        }
        else if (playerClass == "Маг")
        {
            MaxHp = 60;
            MaxMana = 150;
            Damage = 35;
        }

        Hp = MaxHp;
        Mana = MaxMana;
    }

    public void LvlUp()
    {
        Lvl++;
        Expa -= ExpaaDlaSledLvla;
        ExpaaDlaSledLvla = (int)(ExpaaDlaSledLvla * 1.5);

        if (Class == "Воин")
        {
            MaxHp += 30;
            MaxMana += 10;
            Damage += 8;
        }
        else
        {
            MaxHp += 15;
            MaxMana += 30;
            Damage += 12;
        }

        Hp = MaxHp;
        Mana = MaxMana;
        Console.WriteLine($"{Name} достиг {Lvl} уровня, но я создатель сильнее тебя (Я ГЕНИЙ, АБСОЛЮТ и т.д.)");
    }

    public void Stata()
    {
        Console.WriteLine($"=== ХАРАКТЕРИСТИКИ {Name} ===");
        Console.WriteLine($"Класс: {Class}");
        Console.WriteLine($"Уровень: {Lvl}");
        Console.WriteLine($"HP: {Hp}/{MaxHp}");
        Console.WriteLine($"Мана: {Mana}/{MaxMana}");
        Console.WriteLine($"Урон: {Damage}");
        Console.WriteLine($"Деньги: {Money} монет");
        Console.WriteLine($"Опыт: {Expa}/{ExpaaDlaSledLvla}");
    }

    public bool Cast(int manaCost)
    {
        if (Mana >= manaCost)
        {
            Mana -= manaCost;
            return true;
        }
        return false;
    }

    public void Yron(int damage)
    {
        Hp -= damage;
        if (Hp < 0) Hp = 0;
    }

    public bool Smert()
    {
        return Hp > 0;
    }
}