using DalApi;
using DO;

namespace Dal
{
    internal class CustomerImplementation : ICustomer
    {
        public int Create(Customer item)
        {
            Customer? oldCustomer = Read(item.Id);
            if (oldCustomer != null)
            {
                throw new DalAlreadyExistsException($"Customer with ID {item.Id} already exists.");
            }
            DataSource.Customers.Add(item);
            return item.Id;

        }

        public void Delete(int id)
        {
            Customer? customerToDelete = Read(id);
            if (customerToDelete == null)
            {
                throw new DalDoesNotExistException($"Customer with ID {id} not found.");
            }
            DataSource.Customers.Remove(customerToDelete);
        }

        public Customer? Read(int id)
        {
            return DataSource.Customers.FirstOrDefault(c => c.Id == id);
        }

        public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
        {
            return filter == null
                ? DataSource.Customers.Select(c => (Customer?)c).ToList()
                : DataSource.Customers.Where(filter).Select(c => (Customer?)c).ToList();
        }

        public void Update(Customer item)
        {
            Customer? oldCustomer = Read(item.Id);

            if (oldCustomer == null)
            {
                throw new DalDoesNotExistException($"Customer with ID {item.Id} not found.");
            }

            DataSource.Customers.Remove(oldCustomer);
            DataSource.Customers.Add(item);
        }
        public Customer? Read(Func<Customer, bool> filter)
        {
            return DataSource.Customers.FirstOrDefault(filter);
        }
    }

}
