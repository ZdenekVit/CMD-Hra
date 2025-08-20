namespace Hra;
class Program
{
    static void Main(string[] args)
    {
        //instance objektů tříd
        Hero Dash = new Hero("Dash", 3, 15);

        Bandit Keith = new Bandit("Bandit Keith", 1, 5);
        Bandit Ben = new Bandit("Bandit Ben", 2, 8);

        Knight Leeroy = new Knight("Knight Leeroy", 3, 12);
        Knight Seth = new Knight("Knight Seth", 5, 15);

        Dragon BlueDrag = new Dragon("Blue Dragon", 7, 20, 2);
        Dragon RedDrag = new Dragon("Red Dragon", 8, 20, 3);
        Dragon BlackDrag = new Dragon("Black Dragon", 10, 25, 4);

        Backpack _Backpack = new Backpack();
        Item Dagger = new Weapon(2, "Dagger");
        Item Sword = new Weapon(8, "Sword");
        Item Axe = new Weapon(12, "Axe");
        Item DmgPotion = new Potion("Potion of Strength","DmgUp");
        Item HpPotion = new Potion("Potion of Health", "HpUp");

        Console.WriteLine("Do you want to play? ");
        Console.WriteLine("1-Yes");
        Console.WriteLine("2-No");
        string input = Console.ReadLine();
        if(int.TryParse(input, out int choice))
        {
            switch (choice)
            {
                case 1:
                    Story.BeforeBandits();

                    _Backpack.Add(Dagger);
                    _Backpack.Add(HpPotion);

                    Battle.WithBandit(Dash, Keith,_Backpack);
                    Battle.WithBandit(Dash, Ben,_Backpack);

                    Dash.LevelUp();

                    Sword.Found();
                    _Backpack.Add(Sword);
                    

                    Story.BeforeKnights();
                    Battle.WithKnight(Dash, Leeroy, _Backpack);
                    Battle.WithKnight(Dash, Seth, _Backpack);

                    Dash.LevelUp();

                    Axe.Found();
                    DmgPotion.Found();
                    _Backpack.Add(Axe);
                    _Backpack.Add(DmgPotion);

                    Story.BeforeDragons();
                    Battle.WithDragon(Dash, BlueDrag, _Backpack);
                    Battle.WithDragon(Dash, RedDrag, _Backpack);
                    Battle.WithDragon(Dash, BlackDrag, _Backpack);

                    Story.TheEnd();
                    break;
                case 2: Console.ReadKey();
                    break;
                default:
                    break;
            }
        }


    }
}
