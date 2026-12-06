using DALRecepies;
using Entities;
using System;
using System.Collections.Generic;

namespace BLLRecepies
{
    public class KitchenBL
    {
        private readonly KitchenDAL _dal = new KitchenDAL();

        public List<Kitchen> GetAll()
        {
            return _dal.GetAll();
        }

        public Kitchen? GetById(int id)
        {
            return _dal.GetById(id);
        }

        public void AddNew(Kitchen kitchen)
        {
            if (string.IsNullOrWhiteSpace(kitchen.Name))
            {
                throw new Exception("חובה להזין שם מטבח");
            }

            _dal.AddNew(kitchen);
        }

        public bool Update(Kitchen kitchen)
        {
            if (string.IsNullOrWhiteSpace(kitchen.Name))
            {
                throw new Exception("חובה להזין שם מטבח");
            }

            return _dal.Update(kitchen);
        }

        public bool Delete(int id)
        {
            return _dal.Delete(id);
        }
    }
}