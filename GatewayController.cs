using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VeriVoxApiGateway
{
    [Route("api/[controller]")]
    [ApiController]
    public class GatewayController : ControllerBase
    {

        [HttpGet("getuser")]
        public async Task<object> GetUsers()
        {
            return Ok("hello there");
        }


    }
}
