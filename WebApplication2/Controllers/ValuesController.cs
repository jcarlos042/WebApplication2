using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using WebApplication2.Repositories;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {

        private readonly ValueRepositorie valueRepositorie;

        public ValuesController(ValueRepositorie valueRepositories) 
        {
            valueRepositorie = valueRepositories;
        }

        // GET: api/<ValuesController>
        [HttpGet]
        public IActionResult Get(int id)
        {
            var item = valueRepositorie.Get(id);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        // POST api/<ValuesController>
        [HttpPost]
        public ActionResult Create([FromBody] Values item)
        {
            if (item == null)
                return BadRequest();

            var createdItem = valueRepositorie.Create(item);
            return CreatedAtAction(nameof(Get), new { id = createdItem.ID }, createdItem);
        }
          
        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
