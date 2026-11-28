using Microsoft.AspNetCore.Mvc;
using Services.Zone;

namespace Controllers
{
    [ApiController]
    [Route("api")]
    public class UserController : ControllerBase
    {

        [HttpGet("safe/zone/{latitude}/{longitude}/{radius}")]
        public async Task<IActionResult> GetSafeLocation(double latitude, double longitude, double radius)
        {

            var zone = await SafeZoneService.getZone(latitude, longitude, radius);

            if(zone == null)
            {



                return NotFound("Location Safe not found");
            }

            return Ok(zone);
        }


        [HttpGet("danger/zone/{latitude}/{longitude}/{radius}")]
        public async Task<IActionResult> GetDangerLocation(double latitude, double longitude, double radius)
        {
            var zone = await DangerZoneService.getZone(latitude, longitude, radius);

            if (zone == null)
            {
                return NotFound("Location Danger not found");
            }

            return Ok(zone);
        }

    }
}
