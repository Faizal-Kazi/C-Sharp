using System;

class HotelMenu
{
    static void Main()
    {
        string[] item = new string[20];
        int[] price = new int[20];
        int[] qty = new int[20];
        int[] totalItem = new int[20];

        int i = 0;
        int total = 0;
        int choice, Qty;
        string d;

        do
        {
            Console.WriteLine("1. Dabeli   Rs-100");
            Console.WriteLine("2. Pizza    Rs-250");
            Console.WriteLine("3. Khavsa   Rs-120");
            Console.WriteLine("4. Meggi    Rs-130");
            Console.WriteLine("5. Vadapav  Rs-150");

            Console.Write("\nEnter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("You selected Dabeli");
                    Console.Write("Enter quantity: ");
                    Qty = Convert.ToInt32(Console.ReadLine());

                    item[i] = "Dabeli";
                    price[i] = 100;
                    qty[i] = Qty;
                    totalItem[i] = 100 * Qty;
                    total += totalItem[i];
                    i++;
                    break;

                case 2:
                    Console.WriteLine("You selected Pizza");
                    Console.Write("Enter quantity: ");
                    Qty = Convert.ToInt32(Console.ReadLine());

                    item[i] = "Pizza";
                    price[i] = 250;
                    qty[i] = Qty;
                    totalItem[i] = 250 * Qty;
                    total += totalItem[i];
                    i++;
                    break;

                case 3:
                    Console.WriteLine("You selected Khavsa");
                    Console.Write("Enter quantity: ");
                    Qty = Convert.ToInt32(Console.ReadLine());

                    item[i] = "Khavsa";
                    price[i] = 120;
                    qty[i] = Qty;
                    totalItem[i] = 120 * Qty;
                    total += totalItem[i];
                    i++;
                    break;

                case 4:
                    Console.WriteLine("You selected Meggi");
                    Console.Write("Enter quantity: ");
                    Qty = Convert.ToInt32(Console.ReadLine());

                    item[i] = "Meggi";
                    price[i] = 130;
                    qty[i] = Qty;
                    totalItem[i] = 130 * Qty;
                    total += totalItem[i];
                    i++;
                    break;

                case 5:
                    Console.WriteLine("You selected Vadapav");
                    Console.Write("Enter quantity: ");
                    Qty = Convert.ToInt32(Console.ReadLine());

                    item[i] = "Vadapav";
                    price[i] = 150;
                    qty[i] = Qty;
                    totalItem[i] = 150 * Qty;
                    total += totalItem[i];
                    i++;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

            Console.Write("\nDo you want to continue (yes/no): ");
            d = Console.ReadLine();

        } while (d.ToLower() == "yes");

        Console.WriteLine("\n----------- BILL -----------");

        for (int j = 0; j < i; j++)
        {
            Console.WriteLine(item[j] + "  Rs " + price[j] +
                              "  Qty " + qty[j] +
                              "  Total " + totalItem[j]);
        }

        Console.WriteLine("----------------------------");
        Console.WriteLine("Total Amount = Rs " + total);
    }
}
