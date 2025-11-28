using InventoryApi.Entities;
using InventoryApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepository _repo;
        public ProductsController(ProductRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var p = _repo.GetById(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name)) return BadRequest("Name is required");
            var id = _repo.Create(p);
            p.Id = id;
            return CreatedAtAction(nameof(Get), new { id = id }, p);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Product p)
        {
            var exists = _repo.GetById(id);
            if (exists == null) return NotFound();
            _repo.Update(id, p);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var exists = _repo.GetById(id);
            if (exists == null) return NotFound();
            _repo.Delete(id);
            return NoContent();
        }
    }
}
