public class Enemy
{
    public string Name { get; set; }
    public string Rank { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Mana { get; set; }
    public int Damage { get; set; }
    public int Lvl { get; set; }
    public int PolychExpa { get; set; }
    public int PolychMoney { get; set; }

    public Enemy(string rank, int playerLvl)
    {
        Rank = rank;
        Random rnd = new Random();

        switch (rank)
        {
            case "Обычный":
                Lvl = rnd.Next(1, 11);
                MaxHp = rnd.Next(10, 51);
                Damage = rnd.Next(5, 15);
                PolychExpa = rnd.Next(10, 25);
                PolychMoney = rnd.Next(5, 20);
                Name = NameRandom("Обычный");
                break;
            case "Новичок":
                Lvl = rnd.Next(11, 21);
                MaxHp = rnd.Next(50, 251);
                Damage = rnd.Next(15, 30);
                PolychExpa = rnd.Next(25, 60);
                PolychMoney = rnd.Next(20, 50);
                Name = NameRandom("Новичок");
                break;
            case "Угроза":
                Lvl = rnd.Next(21, 51);
                MaxHp = rnd.Next(250, 751);
                Damage = rnd.Next(30, 60);
                PolychExpa = rnd.Next(60, 150);
                PolychMoney = rnd.Next(50, 120);
                Name = NameRandom("Угроза");
                break;
            case "Босс-миф":
                Lvl = rnd.Next(51, 101);
                MaxHp = rnd.Next(1000, 5001);
                Damage = rnd.Next(80, 150);
                PolychExpa = rnd.Next(200, 500);
                PolychMoney = rnd.Next(150, 400);
                Name = NameRandom("Босс-миф");
                break;
            case "Катастрофа":
                Lvl = rnd.Next(101, 201);
                MaxHp = rnd.Next(5000, 10001);
                Damage = rnd.Next(150, 300);
                PolychExpa = rnd.Next(500, 1000);
                PolychMoney = rnd.Next(400, 800);
                Name = NameRandom("Катастрофа");
                break;
        }

        Hp = MaxHp;
        Mana = 100;
    }

    private string NameRandom(string rank)
    {
        var NazvanieMoba = new Dictionary<string, string[]>
        {
            ["Обычный"] = new[] { "Гоблин", "Слайм", "Крыса", "Волк", "Скелет" },
            ["Новичок"] = new[] { "Орк", "Тролль", "Оборотень", "Зомби", "Гарпия" },
            ["Угроза"] = new[] { "Демон", "Вампир", "Лич", "Драконид", "Элементаль" },
            ["Босс-миф"] = new[] { "Древний Дракон", "Повелитель Тьмы", "Король Демонов", "Архилич", "Титан" },
            ["Катастрофа"] = new[] { "Бог Хаоса", "Великий Древний", "Пожиратель Миров", "Вечный Ужас", "Абсолютное Зло" }
        };

        return NazvanieMoba[rank][new Random().Next(5)];
    }

    public void Stats()
    {
        Console.WriteLine($"=== {Name} ({Rank}) ===");
        Console.WriteLine($"Уровень: {Lvl}");
        Console.WriteLine($"HP: {Hp}/{MaxHp}");
        Console.WriteLine($"Урон: {Damage}");
        Console.WriteLine();
    }

    public void PolychYron(int damage)
    {
        Hp -= damage;
        if (Hp < 0) Hp = 0;
    }

    public bool Smert()
    {
        return Hp > 0;
    }

    public int Attack()
    {
        return Damage;
    }
}