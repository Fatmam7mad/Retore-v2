using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")] //https://localhost:5001/api/products
    [ApiController]
    public class ProducsController(StoreContext context) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Product>> GetProducts()
        {
            return context.MyProperty.ToList();
        }
        [HttpGet("{id}")]//api/products/2
        public ActionResult<Product> GetProduct(int id)
        {
            var product = context.MyProperty.Find(id);
            if (product == null) return NotFound();
            return product;
        }
    }
}
