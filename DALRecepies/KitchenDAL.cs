using System.Collections.Generic;
using System.Linq;

namespace DALRecepies
{
    public class KitchenDAL
    {
        public List<Kitchen> GetAll()
        {
            using (var context = new RecipesContext())
            {
                return context.Kitchens.ToList();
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
    }
}