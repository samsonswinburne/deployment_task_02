using azure_api_application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace azure_api_application.Controllers
{
    [ApiController]
    [Route("country")]
    public class CountryController : ControllerBase
    {
        private readonly CountryService _countryService;
        public CountryController(CountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpGet("{countryName}")]
        public async Task<ActionResult<JsonElement>> GetCountry([FromRoute] string countryName)
        {
            var res = await _countryService.GetCountry(countryName);
            if (res is null)
            {
                return NotFound();
            }
            return Ok(res);
        }
    }
}
