using Entities;
using DALRecepies;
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

        public void AddNew(Kitchen kitchen)
        {
            if (string.IsNullOrWhiteSpace(kitchen.Name))
            {
                throw new Exception("חובה להזין שם מטבח");
            }

            _dal.AddNew(kitchen);
        }
    }
}