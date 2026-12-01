global using BLLRecepies;
using Microsoft.AspNetCore.Mvc;
using Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitchenController : ControllerBase
    {
     

        // GET api/<KitchenController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        public List<Kitchen> GetKitchen() { 
        KitchenBL bl=new KitchenBL();
            return  bl.GetAll();
          
        }

        // POST api/<KitchenController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<KitchenController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<KitchenController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
