using DalApi;
using DO;
namespace Dal;
using System.Linq;



internal class ProductImplementation : IProduct
{
    public int Create(Product item)
    {
        int newId = DataSource.Config.NextProductId;

        Product newProduct = item with { Id = newId };

        DataSource.Products.Add(newProduct);

        return newId;
    }

    public void Delete(int id)
    {
        Product? productToDelete = Read(id);
        if (productToDelete == null)
        {
            throw new DalDoesNotExistException($"Product with ID {id} not found.");
        }
        DataSource.Products.Remove(productToDelete);
    }

    public Product? Read(int id)
    {
       return DataSource.Products.FirstOrDefault(p => p.Id == id);
    }

    public List<Product?> ReadAll(Func<Product, bool>? filter = null)
    {
        return filter == null
            ? DataSource.Products.Select(p => (Product?)p).ToList()
            : DataSource.Products.Where(filter).Select(p => (Product?)p).ToList();
    }

    public void Update(Product item)
    {
        Product? oldProduct = Read(item.Id);

        if (oldProduct == null)
        {
            throw new DalDoesNotExistException($"Product with ID {item.Id} not found.");
        }

        DataSource.Products.Remove(oldProduct);
        DataSource.Products.Add(item);
    }
    public Product? Read(Func<Product, bool> filter)
    {
        return DataSource.Products.FirstOrDefault(filter);
    }
}
