
using DalApi;
using DO;
using System.Collections.Generic;
using System.Reflection;
using Tools;

namespace Dal
{
    internal class SaleImplementation : ISale
    {
        public int Create(Sale item)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            int newId = DataSource.Config.NextSaleId;
            Sale newSale = item with { Id = newId };
            DataSource.Sales.Add(newSale);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");

            return newId;
        }

        public void Delete(int id)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            Sale? saleToDelete = Read(id);

            if (saleToDelete == null)
            {
                throw new DalDoesNotExistException(
                    $"Sale with ID {id} not found.");
            }

            DataSource.Sales.Remove(saleToDelete);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");
        }

        public Sale? Read(int id)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            Sale? sale = DataSource.Sales.FirstOrDefault(s => s.Id == id);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");

            return sale;
        }

        public List<Sale?> ReadAll(Func<Sale, bool>? filter = null)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            List<Sale?> sales = filter == null
                ? DataSource.Sales.Select(s => (Sale?)s).ToList()
                : DataSource.Sales.Where(filter).Select(s => (Sale?)s).ToList();

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");

            return sales;
        }

        public void Update(Sale item)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            Sale? oldSale = Read(item.Id);

            if (oldSale == null)
            {
                throw new DalDoesNotExistException(
                    $"Sale with ID {item.Id} not found.");
            }

            DataSource.Sales.Remove(oldSale);
            DataSource.Sales.Add(item);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");
        }

        public Sale? Read(Func<Sale, bool> filter)
        {
            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Starting");

            Sale? sale = DataSource.Sales.FirstOrDefault(filter);

            LogManager.WriteToLog(
                MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
                MethodBase.GetCurrentMethod()!.Name,
                "Ending");

            return sale;
        }
    }
}
