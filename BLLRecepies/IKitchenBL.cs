using DAL_API;
using Entities;

namespace BLLRecepies
{
    public interface IKitchenBL
    {
        List<Kitchen> GetAll();
        Kitchen? GetById(int id);
        void AddNew(Kitchen kitchen);
        bool Update(Kitchen kitchen);
        bool Delete(int id);
    }
}