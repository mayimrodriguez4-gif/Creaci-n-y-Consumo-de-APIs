using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.Services;
using MiPrimerAPI.Services.ExternalModels;

namespace MiPrimerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalController : ControllerBase
    {
        private readonly ExternalApiService _apiService;

        public ExternalController(ExternalApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers([FromQuery] int page = 1)
        {
            List<User> users;
            try
            {
                users = await _apiService.GetUsersAsync(page);
            }
            catch (Exception ex)
            {
                return StatusCode(502, new { message = "Error al consumir la API externa", detail = ex.Message });
            }

            return Ok(users);
        }
    }
}

