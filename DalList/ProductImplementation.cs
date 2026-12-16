using DalApi;
using DO;
namespace Dal;

using System.Linq;
using System.Reflection;
using Tools;



internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        "Starting");
        int newId = DataSource.Config.NextProductId;

        Product newProduct = item with { Id = newId };

        DataSource.Products.Add(newProduct);
        LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        "Ending");
        return newId;
    }

    public void Delete(int id)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        "Starting");
        Product? productToDelete = Read(id);
        if (productToDelete == null)
        {
            throw new DalDoesNotExistException($"Product with ID {id} not found.");
        }
        DataSource.Products.Remove(productToDelete);
        LogManager.WriteToLog(
    MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
    MethodBase.GetCurrentMethod()!.Name,
    "Ending");

    }

    public Product? Read(int id)
    {
        LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Starting");

        Product? result = DataSource.Products.FirstOrDefault(p => p.Id == id);

        LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Ending");

        return result;
    }

    public List<Product?> ReadAll(Func<Product, bool>? filter = null)
    {
        LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Starting");

        List<Product?> result;

        if (filter == null)
        {
            result = DataSource.Products
                .Select(p => (Product?)p)
                .ToList();
        }
        else
        {
            result = DataSource.Products
                .Where(filter)
                .Select(p => (Product?)p)
                .ToList();
        }

        LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Ending");

        return result;
    }

    public void Update(Product item)
    {
        LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        "Starting");
        Product? oldProduct = Read(item.Id);

        if (oldProduct == null)
        {
            throw new DalDoesNotExistException($"Product with ID {item.Id} not found.");
        }

        DataSource.Products.Remove(oldProduct);
        DataSource.Products.Add(item);
        LogManager.WriteToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        "Ending");

    }
    public Product? Read(Func<Product, bool> filter)
    {
        LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Starting");

        Product? result = DataSource.Products.FirstOrDefault(filter);

        LogManager.WriteToLog(
            MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Ending");

        return result;
    }
}
