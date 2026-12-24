using DAL_API;
using Entities;
using System;
using System.Collections.Generic;

namespace BLLRecepies
{
    public class KitchenBL : IKitchenBL
    {
        private readonly IRecepies _dal;

        public KitchenBL(IRecepies dal)
        {
            _dal = dal;
        }

        public List<Kitchen> GetAll() => _dal.GetAll();
        public Kitchen? GetById(int id) => _dal.GetById(id);

        public void AddNew(Kitchen kitchen)
        {
            if (string.IsNullOrWhiteSpace(kitchen.Name))
                throw new Exception("חובה להזין שם מטבח");

            _dal.AddNew(kitchen);
        }

        public bool Update(Kitchen kitchen)
        {
            if (string.IsNullOrWhiteSpace(kitchen.Name))
                throw new Exception("חובה להזין שם מטבח");

            return _dal.Update(kitchen);
        }

        public bool Delete(int id) => _dal.Delete(id);
    }
}