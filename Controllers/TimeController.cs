using Microsoft.AspNetCore.Mvc;
using RandomAPI.Service.Interfaces;

namespace RandomAPI.Controllers
{
    [Route("time")]
    public class TimeController
    {
        private readonly ILogger<TimeController> _logger;
        private readonly ITimeService _timeService;

        public TimeController(ITimeService timeService, ILogger<TimeController> logger)
        {
            _timeService = timeService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetCurrentTime()
        {
            try
            {
                var currentTime = _timeService.GetCurrentTime();
                return new JsonResult(new { time = currentTime });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting the current time.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}