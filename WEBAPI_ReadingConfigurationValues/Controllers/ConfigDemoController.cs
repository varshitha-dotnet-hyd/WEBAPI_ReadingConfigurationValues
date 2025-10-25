using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WEBAPI_ReadingConfigurationValues.Models;

namespace WEBAPI_ReadingConfigurationValues.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigDemoController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MySettings _optionsSettings;

        public ConfigDemoController(IConfiguration configuration, IOptions<MySettings> options)
        {
            _configuration = configuration;
            _optionsSettings = options.Value;
        }

        [HttpGet]
        public IActionResult Get()
        {
            // Read configuration manually
            var manualSettings = new MySettings
            {
                ApplicationName = _configuration["MySettings:ApplicationName"],
                Version = _configuration["MySettings:Version"],
                MaxItems = int.Parse(_configuration["MySettings:MaxItems"])
            };

            // Return both manual and options values
            var result = new
            {
                ManualRead = manualSettings,
                OptionsPattern = _optionsSettings
            };

            return Ok(result);
        }
    }
}
