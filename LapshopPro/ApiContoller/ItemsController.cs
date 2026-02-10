using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using Microsoft.AspNetCore.Mvc;


namespace LapshopPro.ApiContoller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItems _items;
        public ItemsController(IItems items)
        {
            _items = items;
        }
        /// <summary>
        /// Get All Items From Database Based Of TbItems
        /// </summary>
        /// <returns></returns>
        // GET: api/items
        [HttpGet]
        public ActionResult<ApiResponse<List<TbItem>>> Get()
        {
            var data = _items.GetAllItems();
            var apiResponse = new ApiResponse<List<TbItem>>
            {
                Data = data,
                StatusCode = 200
            };
            return Ok(apiResponse);
        }

        // GET: api/items/5

        /// <summary>
        /// Filter Item By ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [HttpGet("{id:int}")]
        public ActionResult<ApiResponse<TbItem>> Get(int id)
        {
            var item = _items.FindByID(id);
            if (item == null)
            {
                return NotFound(new ApiResponse<TbItem> { StatusCode = 404, Errors = new List<string> { "Item not found" } });
            }

            return Ok(new ApiResponse<TbItem> { Data = item, StatusCode = 200 });
        }

        // POST: api/items
        [HttpPost]
        public ActionResult<ApiResponse<bool>> Post([FromBody] TbItem value)
        {
            // التحقق من صحة الموديل (Model Validation)
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var apiResponse = new ApiResponse<bool>();
            try
            {
                apiResponse.Data = _items.Save(value);
                apiResponse.StatusCode = 200;
                return Ok(apiResponse);
            }
            catch (Exception ex)
            {
                apiResponse.Data = false;
                apiResponse.Errors = new List<string> { ex.Message };
                apiResponse.StatusCode = 500;
                return StatusCode(500, apiResponse);
            }
        }

        // DELETE: api/items/5
        [HttpDelete("{id:int}")] // استخدام HttpDelete هو المعيار الصحيح
        public IActionResult Delete(int id)
        {
            var success = _items.Delete(id);
            if (!success) return NotFound();
            return Ok();
        }
    }
}






//namespace LapshopPro.ApiContoller
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class ItemsController : ControllerBase
//    {
//        private readonly IItems _items;
//        public ItemsController(IItems items)
//        {
//            _items = items;
//        }
//        // GET: api/items
//        [HttpGet]
//        public ActionResult<ApiResponse<List<TbItem>>> Get()
//        {
//            var apiResponse = new ApiResponse<List<TbItem>>
//            {
//                Data = _items.GetAllItems(),
//                Errors = null,
//                StatusCode = 200
//            };
//            return Ok(apiResponse);
//        }
//        // GET: api/items/5
//        [HttpGet("{id:int}")]
//        public ActionResult<ApiResponse<TbItem>> Get(int id)
//        {
//            var apiResponse = new ApiResponse<TbItem>
//            {
//                Data = _items.FindByID(id),
//                Errors = null,
//                StatusCode = 200
//            };
//            return Ok(apiResponse);
//        }


//        // GET: api/items/by-category/3
//        [HttpGet("by-category/{categoryId:int}")]
//        public ActionResult<ApiResponse<List<VwItem>>> GetByCategoryId(int categoryId)
//        {
//            var apiResponse = new ApiResponse<List<VwItem>>
//            {
//                Data = _items.GetListItemList(categoryId, null),
//                Errors = null,
//                StatusCode = 200
//            };
//            return Ok(apiResponse);
//        }
//        // POST: api/items
//        [HttpPost]
//        public ActionResult<ApiResponse<bool>> Post([FromBody] TbItem value)
//        {
//            var apiResponse = new ApiResponse<bool>();
//            try
//            {
//                apiResponse.Data = _items.Save(value);
//                apiResponse.Errors = null;
//                apiResponse.StatusCode = 200;
//                return Ok(apiResponse);
//            }
//            catch (Exception ex)
//            {
//                apiResponse.Data = false;
//                apiResponse.Errors = new List<string> { ex.Message };
//                apiResponse.StatusCode = 500;
//                return StatusCode(500, apiResponse);
//            }
//        }
//        // POST: api/items/delete
//        [HttpPost("delete")]
//        public IActionResult Delete([FromBody] int id)
//        {
//            _items.Delete(id);
//            return Ok();
//        }
//    }
//}