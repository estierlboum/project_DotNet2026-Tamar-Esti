using DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal
{
    internal class CustomerImplementation : ICustomer
    {
        public int Create(Customer item)
        {
            LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Starting");
            Customer? oldCustomer = Read(item.Id);
            if (oldCustomer != null)
            {
                throw new DalAlreadyExistsException($"Customer with ID {item.Id} already exists.");
            }
            DataSource.Customers.Add(item);
            LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
            MethodBase.GetCurrentMethod()!.Name,
            "Ending");
            return item.Id;

        }

        public void Delete(int id)
        {
           LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
           MethodBase.GetCurrentMethod()!.Name,
           "Starting");
            Customer? customerToDelete = Read(id);
            if (customerToDelete == null)
            {
                throw new DalDoesNotExistException($"Customer with ID {id} not found.");
            }
            DataSource.Customers.Remove(customerToDelete);
            LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
           MethodBase.GetCurrentMethod()!.Name,
           "Ending");
        }

        public Customer? Read(int id)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            Customer? result = DataSource.Customers.FirstOrDefault(c => c.Id == id);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");

            return result;
        }

        public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            List<Customer?> result = filter == null
                ? DataSource.Customers.Select(c => (Customer?)c).ToList()
                : DataSource.Customers.Where(filter).Select(c => (Customer?)c).ToList();

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");

            return result;
        }

        public void Update(Customer item)
        {
           LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
           MethodBase.GetCurrentMethod()!.Name,
           "Starting");
            Customer? oldCustomer = Read(item.Id);

            if (oldCustomer == null)
            {
                throw new DalDoesNotExistException($"Customer with ID {item.Id} not found.");
            }

            DataSource.Customers.Remove(oldCustomer);
            DataSource.Customers.Add(item);
            LogManager.WriteToLog(MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
           MethodBase.GetCurrentMethod()!.Name,
           "Ending");
        }
        public Customer? Read(Func<Customer, bool> filter)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            Customer? result = DataSource.Customers.FirstOrDefault(filter);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");

            return result;
        }
    }

}
