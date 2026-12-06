
namespace DalApi
{
   public interface ICrud<T>
    {
        int Create(T item); //Creates new entity object in DAL
        T? Read(int id);
        T? Read(Func<T, bool> filter); //Reads entity object by its ID 
        List<T?> ReadAll(Func<T, bool>? filter = null); // Reads all entities, optionally filtered
        void Update(T item); //Updates entity object
        void Delete(int id); //Deletes an object by its Id

    }
}
