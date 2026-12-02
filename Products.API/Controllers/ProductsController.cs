using Microsoft.AspNetCore.Mvc;

namespace Products.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {

        [HttpGet("GetProducts")]
        public IActionResult GetProducts()
        {
            return Ok(new List<string>{ "NY" , "AV" , "MM" });
        }
    }
}
