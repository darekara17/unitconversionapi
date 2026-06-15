using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class ConversionController : ControllerBase
    {
        private readonly IUnitConversionService _conversionService;

        public ConversionController(IUnitConversionService conversionService)
        {
            _conversionService = conversionService;
        }

        [HttpPost]
        public ActionResult<ConversionResponse> Post([FromBody] ConversionRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                return Ok(_conversionService.Convert(request));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public ActionResult<ConversionResponse> Get([FromQuery] string category, [FromQuery] string fromUnit, [FromQuery] string toUnit, [FromQuery] double value)
        {
            try
            {
                var request = new ConversionRequest
                {
                    Category = category,
                    FromUnit = fromUnit,
                    ToUnit = toUnit,
                    Value = value,
                };

                return Ok(_conversionService.Convert(request));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("categories")]
        public ActionResult<IReadOnlyCollection<string>> GetCategories()
        {
            return Ok(_conversionService.GetSupportedCategories());
        }

        [HttpGet("units/{category}")]
        public ActionResult<IReadOnlyCollection<string>> GetUnits(string category)
        {
            try
            {
                return Ok(_conversionService.GetSupportedUnits(category));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
