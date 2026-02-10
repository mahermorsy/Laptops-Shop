using LapshopPro.Models;
using Microsoft.AspNetCore.Mvc;

namespace LapshopPro.ApiContoller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // الأفضل DI، لكن هنخليك على كودك مؤقتًا
        private readonly LapShopContext _context = new LapShopContext();

        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new[] { "value1", "value2" };
        }

        [HttpGet("{id:int}")]  // api/values/5
        public string Get(int id)
        {
            return "value";
        }

        [HttpGet("GetById/{id:int}")]  // api/values/GetById/5
        public string GetById(int id)
        {
            return "value" + id;
        }

        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            return Ok();
        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, [FromBody] string value)
        {
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            return Ok();
        }
    }
}
