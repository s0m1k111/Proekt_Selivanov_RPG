using System;

public class Program
{
    private static Player player;
    private static Shop shop;

    public static void Main(string[] args)
    {
        Console.WriteLine("=== ДОБРО ПОЖАЛОВАТЬ В MINI-RPG! ===");
        Console.WriteLine("=== Данный проект сделал лучший человек в мире(Селиванов Павел ИСП233) github: s0m1k111 ===");
        CreatePlayer();
        Console.WriteLine();
        shop = new Shop();

        bool playing = true;
        while (playing)
        {
            MainMenu();
            Console.WriteLine();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    StartBattle();
                    Console.WriteLine();
                    break;
                case "2":
                    Shopik();
                    Console.WriteLine();
                    break;
                case "3":
                    player.Stata();
                    Console.WriteLine();
                    break;
                case "4":
                    Console.WriteLine("Спасибо за игру!");
                    playing = false;
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    private static void CreatePlayer()
    {
        Console.Write("Введите имя вашего героя: ");
        string name = Console.ReadLine();

        Console.WriteLine("Выберите класс:");
        Console.WriteLine("1. Воин (высокое HP, средний урон)");
        Console.WriteLine("2. Маг (низкое HP, высокий урон, много маны)");

        string classCifra = Console.ReadLine();
        string playerClass = classCifra == "1" ? "Воин" : "Маг";

        player = new Player(name, playerClass);
        Console.WriteLine($"Создан герой: {name} - {playerClass}");
    }

    private static void MainMenu()
    {
        Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
        Console.WriteLine("1. Отправиться в бой");
        Console.WriteLine("2. Посетить магазин");
        Console.WriteLine("3. Показать характеристики");
        Console.WriteLine("4. Выйти из игры");
        Console.Write("Выберите действие: ");
    }

    private static void Shopik()
    {
        bool shopping = true;
        while (shopping)
        {
            shop.PokazItem(player);
            Console.WriteLine();
            Console.Write("Выберите предмет для покупки: ");

            if (int.TryParse(Console.ReadLine(), out int cifra))
            {
                if (cifra == 0)
                {
                    shopping = false;
                }
                else
                {
                    shop.Proverka(player, cifra);
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("Неверный ввод, боже чел как так можно");
            }
        }
    }

    private static void StartBattle()
    {
        Console.WriteLine("=== ВЫБОР ПРОТИВНИКА ===");
        Console.WriteLine("1. Обычный (легкий)");
        Console.WriteLine("2. Новичок (средний)");
        Console.WriteLine("3. Угроза (сложный)");
        Console.WriteLine("4. Босс-миф (очень сложный)");
        Console.WriteLine("5. Катастрофа (невозможный)");
        Console.Write("Выберите ранг противника: ");

        string[] ranks = { "Обычный", "Новичок", "Угроза", "Босс-миф", "Катастрофа" };

        if (int.TryParse(Console.ReadLine(), out int rankCifra) && rankCifra >= 1 && rankCifra <= 5)
        {
            Enemy enemy = new Enemy(ranks[rankCifra - 1], player.Lvl);
            BirvaShakalov battle = new BirvaShakalov(player, enemy);
            battle.BitvaBalbesov();
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Неверный выбор!");
        }
    }
}