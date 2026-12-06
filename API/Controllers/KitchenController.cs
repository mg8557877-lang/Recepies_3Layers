using BLLRecepies;
using Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitchenController : ControllerBase
    {
        private readonly KitchenBL _bl = new KitchenBL();

        // GET: api/Kitchen
        [HttpGet]
        public ActionResult<List<Kitchen>> GetAll()
        {
            return Ok(_bl.GetAll());
        }

        // GET: api/Kitchen/5
        [HttpGet("{id}")]
        public ActionResult<Kitchen> GetById(int id)
        {
            var kitchen = _bl.GetById(id);
            if (kitchen == null)
            {
                return NotFound($"לא נמצא מטבח עם מזהה {id}");
            }

            return Ok(kitchen);
        }

        // POST: api/Kitchen
        [HttpPost]
        public ActionResult<Kitchen> CreateNew([FromBody] Kitchen kitchen)
        {
            try
            {
                _bl.AddNew(kitchen);
                return Ok(kitchen);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Kitchen/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Kitchen kitchen)
        {
            try
            {
                kitchen.Id = id;
                bool updated = _bl.Update(kitchen);
                if (!updated)
                {
                    return NotFound($"לא נמצא מטבח עם מזהה {id}");
                }

                return Ok(kitchen);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Kitchen/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _bl.Delete(id);
            if (!deleted)
            {
                return NotFound($"לא נמצא מטבח עם מזהה {id}");
            }

            return Ok($"מטבח {id} נמחק בהצלחה");
        }
    }
}