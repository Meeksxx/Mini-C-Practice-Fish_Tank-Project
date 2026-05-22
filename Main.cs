List<Fish> FishTank = new List<Fish>();

Console.WriteLine("\nLet's create a new fish and add it to your own tank!\nChoose a goldfish or a salmon!\n");
string userInput = "";

while (userInput != "stop")
{
    userInput = Console.ReadLine().ToLower();

    if (userInput == "goldfish")
    {
        Console.WriteLine("\nEnter the name of the fish");
        string GoldfishName = Console.ReadLine();

        int  GoldfishSize_int = 0;
        bool ValidNumber      = false;

        while (!ValidNumber)
        {
            Console.WriteLine("\nEnter the size of the fish, in inches!");
            string GoldfishSize = Console.ReadLine();

            if (int.TryParse(GoldfishSize, out GoldfishSize_int))
            {
                ValidNumber = true;
            }
            else
            {
                Console.WriteLine("\nOops, make sure to enter size as a number, in inches!");
            }
        }

        Console.WriteLine("\nnow, Enter the color of the fish");
        string GoldfishColor = Console.ReadLine();

        Console.WriteLine("\nEnter the goldfishes favorite food!");
        string GoldfishFavFood = Console.ReadLine();

        Goldfish goldfish = new Goldfish(GoldfishName, GoldfishSize_int, GoldfishColor, GoldfishFavFood);

        FishTank.Add(goldfish);

        Console.WriteLine("\n---Want to add another fish to the tank? Choose: goldfish or salmon?");
        Console.WriteLine("\n---To exit, type stop");
        Console.WriteLine("\n---To remove fish from the tank type remove");
        Console.WriteLine("\n---To see all the fish you have in the tank, type show all");
    }
    else if (userInput == "salmon")
    {
        Console.WriteLine("\nEnter the name of the fish");
        string SalmonName = Console.ReadLine();

        int  SalmonSize_int = 0;
        bool ValidNumber    = false;

        while (!ValidNumber)
        {
            Console.WriteLine("\nEnter the size of the fish, in inches!");
            string SalmonSize = Console.ReadLine();

            if (int.TryParse(SalmonSize, out SalmonSize_int))
            {
                ValidNumber = true;
            }
            else
            {
                Console.WriteLine("\nOops, make sure to enter size as a number, in inches!");
            }
        }

        Console.WriteLine("\nnow, Enter the color of the fish");
        string SalmonColor = Console.ReadLine();

        Console.WriteLine("\nEnter salmons river of origin!");
        string SalmonOrigin = Console.ReadLine();

        Salmon salmon = new Salmon(SalmonName, SalmonSize_int, SalmonColor, SalmonOrigin);

        FishTank.Add(salmon);

        Console.WriteLine("\n---Want to add another fish to the tank? Choose: goldfish or salmon?");
        Console.WriteLine("\n---To exit, type stop");
        Console.WriteLine("\n---To remove fish from the tank type remove");
        Console.WriteLine("\n---To see all the fish you have in the tank, type show all");
    }
    else if (userInput == "stop")
    {
        continue;
    }
    else if (userInput == "remove")
    {
        Console.WriteLine("\nEnter the name of the fish you would like to remove from the tank");

        string RemovedFish = Console.ReadLine().ToLower();
        var    remover     = FishTank.FirstOrDefault(x => x.Name == RemovedFish);

        if (remover != null)
        {
            FishTank.Remove(remover);
        }

        Console.WriteLine("\n---Want to add another fish to the tank? Choose: goldfish or salmon?");
        Console.WriteLine("\n---To exit, type stop");
        Console.WriteLine("\n---To remove fish from the tank type remove");
        Console.WriteLine("\n---To see all the fish you have in the tank, type show all");
    }
    else if (userInput == "show all")
    {
        foreach (Fish fish in FishTank)
        {
            Console.WriteLine(fish);
        }

        Console.WriteLine("\n---Want to add another fish to the tank? Choose: goldfish or salmon?");
        Console.WriteLine("\n---To exit, type stop");
        Console.WriteLine("\n---To remove fish from the tank type remove");
        Console.WriteLine("\n---To see all the fish you have in the tank, type show all\n");
    }
    else
    {
        Console.WriteLine("\nMake sure to enter a valid input!");
    }
}

Console.WriteLine("\nCongrats on your new fish tank! thanks for playing!");
