using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Security.Claims;

namespace JwtAuthDemo.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            return Ok(new
            {
                Username = User.Identity!.Name,
                Role = User.FindFirst(ClaimTypes.Role)?.Value
            }

                );
        }
        [Authorize(Roles="Admin")]
        [HttpGet("admin-data")]
        public IActionResult AdminData()
        {
            return Ok("Only admin can see this");
        }
    } 
}
