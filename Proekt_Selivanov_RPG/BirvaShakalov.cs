public class BirvaShakalov
{
    private Player player;
    private Enemy enemy;

    public BirvaShakalov(Player player, Enemy enemy)
    {
        this.player = player;
        this.enemy = enemy;
    }

    public void BitvaBalbesov()
    {
        Console.WriteLine($"ВСТРЕЧЕН {enemy.Name} ({enemy.Rank})!");
        Console.WriteLine();
        while (enemy.Smert() && player.Smert())
        {
            Console.WriteLine("=== Ход битвы ===");
            enemy.Stats();
            player.Stata();

            if (!Vibor()) continue;
            if (!enemy.Smert()) break;

            XodBalbesa();
        }
        Console.WriteLine();
        Resultat_Bitvi();
    }

    private bool Vibor()
    {
        Console.WriteLine("Выберите действие:");
        Console.WriteLine("1. Атаковать");
        Console.WriteLine("2. Использовать заклинание (требует 30 маны)");
        Console.WriteLine("3. Попытаться сбежать");
        Console.Write("Ваш выбор: ");

        string cifra = Console.ReadLine();

        switch (cifra)
        {
            case "1":
                int playerDamage = player.Damage;
                enemy.PolychYron(playerDamage);
                Console.WriteLine($"Вы нанесли {playerDamage} урона");
                return true;
            case "2":
                if (player.Cast(30))
                {
                    int spellDamage = player.Damage * 2;
                    enemy.PolychYron(spellDamage);
                    Console.WriteLine($"Вы сделали каст и нанесли {spellDamage} урона");
                    return true;
                }
                else
                {
                    Console.WriteLine("Недостаточно маны для заклинания");
                    return false;
                }
            case "3":
                if (Begyshka())
                {
                    Console.WriteLine("Вы успешно сбежали, повезло");
                    return false;
                }
                else
                {
                    Console.WriteLine("Не удалось сбежать, лол, надо ноги качать");
                    return true;
                }
            default:
                Console.WriteLine("Неверный выбор, как можно выбрать не то? Ты чё слепой?");
                return false;
        }
        Console.WriteLine();
    }

    private void XodBalbesa()
    {
        int enemyDamage = enemy.Attack();
        player.Yron(enemyDamage);
        Console.WriteLine($"{enemy.Name} атаковал и нанес {enemyDamage} урона");
        Console.WriteLine();
    }

    private bool Begyshka()
    {
        Random rnd = new Random();
        return rnd.Next(0, 2) == 0;
    }

    private void Resultat_Bitvi()
    {
        if (player.Smert() && !enemy.Smert())
        {
            Console.WriteLine($"ПОБЕДА! Вы победили {enemy.Name}");
            Console.WriteLine($"Получено: {enemy.PolychMoney} монет и {enemy.PolychExpa} опыта");

            player.Money += enemy.PolychMoney;
            player.Expa += enemy.PolychExpa;

            while (player.Expa >= player.ExpaaDlaSledLvla)
            {
                player.LvlUp();
            }
            Console.WriteLine();
        }
        else if (!player.Smert())
        {
            Console.WriteLine("ВЫ ПОГИБЛИ!");
            player.Hp = 1;
            Console.WriteLine("Вы воскрешены с 1 HP, но потеряли половину денег!");
            player.Money = Math.Max(0, player.Money / 2);
            Console.WriteLine();
        }
    }
}