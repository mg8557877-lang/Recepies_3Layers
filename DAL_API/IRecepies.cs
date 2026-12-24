using Entities;

namespace DAL_API
{
    public interface IRecepies
    {
        List<Kitchen> GetAll();
        Kitchen? GetById(int id);
        void AddNew(Kitchen kitchen);
        bool Update(Kitchen kitchen);
        bool Delete(int id);
    }
}