using AuthApi.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    [HttpGet("admin-data")]
    public IActionResult GetAdminInfo()
    {
        return Ok(ApiResponse<object>.SuccessResponse(new { Info = "Secure Admin Portal" }, "Admin data retrieved"));
    }
}
