using DAL_API;
using Entities;
using System.Collections.Generic;
using System.Linq;

namespace DALRecepies
{
    public class KitchenDAL : IRecepies
    {
  public List<Kitchen> GetAll()
        {
            using (var context = new RecipesContext())
            {
                return context.Kitchens.ToList();
            }
        }

        public Kitchen? GetById(int id)
        {
            using (var context = new RecipesContext())
            {
                return context.Kitchens.Find(id);
            }
        }

        public void AddNew(Kitchen kitchen)
        {
            using (var context = new RecipesContext())
            {
                context.Kitchens.Add(kitchen);
                context.SaveChanges();
            }
        }

        public bool Update(Kitchen kitchen)
        {
            using (var context = new RecipesContext())
            {
                var existing = context.Kitchens.Find(kitchen.Id);
                if (existing == null)
                    return false;

                existing.Name = kitchen.Name;
                context.SaveChanges();
                return true;
            }
        }

        public bool Delete(int id)
        {
            using (var context = new RecipesContext())
            {
                var existing = context.Kitchens.Find(id);
                if (existing == null)
                    return false;

                context.Kitchens.Remove(existing);
                context.SaveChanges();
                return true;
            }
        }
    }
}