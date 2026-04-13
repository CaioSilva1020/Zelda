using Microsoft.AspNetCore.Mvc;
using ZeldaIntegrationApi.Models;
using ZeldaIntegrationApi.Services;

namespace ZeldaIntegrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CharactersController : ControllerBase
    {
        private readonly IZeldaService _zeldaService;

        public CharactersController(IZeldaService zeldaService)
        {
            _zeldaService = zeldaService;
        }

        [HttpGet]
        public async Task<ActionResult<ZeldaApiResponse<List<Character>>>> GetCharacters([FromQuery] int limit = 20, [FromQuery] int page = 0, [FromQuery] string? name = null)
        {
            try
            {
                var result = await _zeldaService.GetCharactersAsync(limit, page, name);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ZeldaApiResponse<Character>>> GetCharacterById(string id)
        {
            try
            {
                var result = await _zeldaService.GetCharacterByIdAsync(id);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
