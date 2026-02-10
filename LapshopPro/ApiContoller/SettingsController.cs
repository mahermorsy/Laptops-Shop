using Domains;
using LapshopPro.BuinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace LapshopPro.ApiContoller
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly ISettings _settings;

        public SettingsController(ISettings settings)
        {
            _settings = settings;
        }

        // ✅ الحل الصحيح
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var settings = _settings.GetAllSettings();

                if (settings == null)
                {
                    return NotFound(new ApiResponse<tbSettings>
                    {
                        StatusCode = 404,
                        Data = null,
                        Errors = new List<string> { "Settings not found" }
                    });
                }

                // ✅ رجع ApiResponse
                return Ok(new ApiResponse<tbSettings>
                {
                    StatusCode = 200,
                    Data = settings,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<tbSettings>
                {
                    StatusCode = 500,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            // TODO: Implement this
            return Ok(new ApiResponse<string>
            {
                StatusCode = 200,
                Data = "value",
                Errors = new List<string>()
            });
        }

        [HttpPost]
        public IActionResult Post([FromBody] tbSettings settings)
        {
            try
            {
                // TODO: Add logic to save settings
                return Ok(new ApiResponse<tbSettings>
                {
                    StatusCode = 200,
                    Data = settings,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<tbSettings>
                {
                    StatusCode = 400,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] tbSettings settings)
        {
            try
            {
                // TODO: Add logic to update settings
                return Ok(new ApiResponse<tbSettings>
                {
                    StatusCode = 200,
                    Data = settings,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<tbSettings>
                {
                    StatusCode = 400,
                    Data = null,
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                // TODO: Add logic to delete settings
                return Ok(new ApiResponse<bool>
                {
                    StatusCode = 200,
                    Data = true,
                    Errors = new List<string>()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<bool>
                {
                    StatusCode = 400,
                    Data = false,
                    Errors = new List<string> { ex.Message }
                });
            }
        }
    }
}