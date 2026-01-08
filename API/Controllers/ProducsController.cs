using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace API.Controllers
{
    [Route("api/[controller]")] // سيصبح الآن: api/products https://localhost:5011/api/products
    [ApiController]
    public class ProductsController(StoreContext context) : ControllerBase // تم إضافة حرف t
    {
        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetProducts()
        {
            // تأكد أن MyProperty يحتوي على بيانات في قاعدة البيانات
            return await context.MyProperty.ToListAsync();
        }

        [HttpGet("{id}")] //api/prouducts/2
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await context.MyProperty.FindAsync(id);
            if (product == null) return NotFound();
            return product;
        }
    }
}

