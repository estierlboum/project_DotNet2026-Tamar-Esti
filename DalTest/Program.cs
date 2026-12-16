using DalApi;
using DO;
namespace DalTest;
using System.Reflection;
using Tools;

public delegate T AskFunc<T>(int code = 0);

internal class Program
{
    private static readonly IDal s_dal = new Dal.DalList();
    static void Main(string[] args)
    {
        try
        {
            Initialization.Initialize(s_dal);
            MainMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            ex.ToString());
        }

    }
    private static void MainMenu()
    {
        bool flag = true;
        while (flag)
        {
            int choice = PrintMainMenu();

            if (choice != -1)
            {
                switch (choice)
                {

                    case 0:
                        Console.WriteLine("Exit");
                        flag = false;
                        break;
                    case 1:
                        SubMenu("Products", s_dal.Product, AskProduct);
                        break;

                    case 2:
                        SubMenu("Customers", s_dal.Customer, AskCustomer);
                        break;

                    case 3:
                        SubMenu("Sales", s_dal.Sale, AskSale);
                        break;
                    case 4:
                        LogManager.CleanLog();
                        Console.WriteLine("Log cleaned successfully");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }

        }

    }
    private static int PrintMainMenu()
    {
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Products");
        Console.WriteLine("2. Customers");
        Console.WriteLine("3. Sales");
        Console.WriteLine("4. Clean Log");


        string? input = Console.ReadLine();
        bool success = int.TryParse(input, out int choice);
        if (success)
        {
            return choice;
        }
        else
        {
            Console.WriteLine("Invalid input");
            return -1;
        }
    }
    private static int PrintSubMenu(string item)
    {
        Console.WriteLine(item);
        Console.WriteLine("0. Back");
        Console.WriteLine("1. Create");
        Console.WriteLine("2. Read");
        Console.WriteLine("3. ReadAll");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");

        string? input = Console.ReadLine();
        bool success = int.TryParse(input, out int choice);

        if (success)
        {
            return choice;
        }
        else
        {
            Console.WriteLine("Invalid input");
            return -1;
        }
    }
    private static void SubMenu<T>(string item, ICrud<T> icrud, AskFunc<T> askFunc)
    {
        bool flag = true;
        while (flag)
        {
            int choice = PrintSubMenu(item);
            if (choice == 0)
            {
                flag = false;
            }
            else if (choice == -1)
            {
                continue;
            }
            else if (choice == 1)
            {
                Create(askFunc, icrud);
            }
            else if (choice == 2)
            {
                Read(icrud);
            }
            else if (choice == 3)
            {
                ReadAll(icrud);
            }
            else if (choice == 4)
            {
                Update(askFunc, icrud);
            }
            else if (choice == 5)
            {
                Delete(icrud);
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }
        }


    }
    private static void Create<T>(AskFunc<T> askFunc, ICrud<T> icrud)
    {
        try
        {
            T item = askFunc();
            int id = icrud.Create(item);
            Console.WriteLine(id);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            ex.Message);
        }
    }
    private static void ReadAll<T>(ICrud<T> icrud)
    {
        try
        {
            List<T?> list = icrud.ReadAll();
            foreach (T? item in list)
            {
                Console.WriteLine(item);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            ex.Message);
        }

    }
    private static void Read<T>(ICrud<T> icrud)
    {
        Console.WriteLine("Enter ID:");
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Invalid ID");
            return;
        }
        try
        {
            T? item = icrud.Read(id);
            if (item == null)
                Console.WriteLine("Item not found");
            else
                Console.WriteLine(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            LogManager.WriteToLog(
    MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
    MethodBase.GetCurrentMethod()!.Name,
    ex.Message);
        }
    }
    private static void Update<T>(AskFunc<T> askFunc, ICrud<T> icrud)
    {
        Console.WriteLine("Enter ID:");
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Invalid ID");
            return;
        }
        try
        {
            T item = askFunc(id);
            icrud.Update(item);
            Console.WriteLine("Item updated successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            LogManager.WriteToLog(
    MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
    MethodBase.GetCurrentMethod()!.Name,
    ex.Message);
        }
    }
    private static void Delete<T>(ICrud<T> icrud)
    {
        Console.WriteLine("Enter ID:");
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Invalid ID");
            return;
        }
        try
        {
            icrud.Delete(id);
            Console.WriteLine("Item deleted successfully");

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            LogManager.WriteToLog(
    MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
    MethodBase.GetCurrentMethod()!.Name,
    ex.Message);
        }
    }
    private static Product AskProduct(int code = 0)
    {
        Console.WriteLine("Enter product name:");
        string name = Console.ReadLine() ?? "";

        Console.WriteLine("Enter category:");
        if (!Enum.TryParse(Console.ReadLine(), out Category category))
        {
            throw new Exception("Invalid category");
        }

        Console.WriteLine("Enter price:");
        if (!double.TryParse(Console.ReadLine(), out double price))
        {

            throw new Exception("Invalid price");
        }

        Console.WriteLine("Enter quantity:");
        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            throw new Exception("Invalid quantity");
        }

        return new Product(code, name, category, price, quantity);
    }
    private static Customer AskCustomer(int identity = 0)
    {
        if (identity == 0)
        {
            Console.WriteLine("Enter customer ID:");
            if (!int.TryParse(Console.ReadLine(), out identity))
            {
                throw new Exception("Invalid ID");
            }
        }

        Console.WriteLine("Enter customer name:");
        string name = Console.ReadLine() ?? "";

        Console.WriteLine("Enter address:");
        string address = Console.ReadLine() ?? "";

        Console.WriteLine("Enter phone:");
        string phone = Console.ReadLine() ?? "";

        return new Customer(identity, name, address, phone);
    }
    private static Sale AskSale(int code = 0)
    {
        Console.WriteLine("Enter product ID:");
        if (!int.TryParse(Console.ReadLine(), out int productId))
            throw new Exception("Invalid product ID");

        Console.WriteLine("Enter required quantity:");
        if (!int.TryParse(Console.ReadLine(), out int requiredQuantity))
            throw new Exception("Invalid quantity");

        Console.WriteLine("Enter sale price:");
        if (!double.TryParse(Console.ReadLine(), out double salePrice))
            throw new Exception("Invalid price");

        Console.WriteLine("For club members only? (true/false)");
        if (!bool.TryParse(Console.ReadLine(), out bool isForClubMembersOnly))
            throw new Exception("Invalid input");

        Console.WriteLine("Enter start date:");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime startDate))
            throw new Exception("Invalid date");

        Console.WriteLine("Enter end date:");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime endDate))
            throw new Exception("Invalid date");

        return new Sale(code, productId, requiredQuantity,
            salePrice, isForClubMembersOnly, startDate, endDate);
    }
}