using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RolesController(
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<string>> GetAll()
        => Ok(roleManager.Roles.Select(r => r.Name!).ToList());

    [HttpPost]
    public async Task<Response<string>> Create([FromQuery] string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return new Response<string>(System.Net.HttpStatusCode.BadRequest, "Role name is required");

        if (await roleManager.RoleExistsAsync(roleName))
            return new Response<string>(System.Net.HttpStatusCode.BadRequest, "Role already exists");

        var result = await roleManager.CreateAsync(new IdentityRole(roleName));
        if (!result.Succeeded)
            return new Response<string>(System.Net.HttpStatusCode.BadRequest, result.Errors.Select(e => e.Description).ToList());

        return new Response<string>(System.Net.HttpStatusCode.OK, "Role created");
    }

    [HttpPost("assign")]
    public async Task<Response<string>> Assign([FromQuery] string userId, [FromQuery] string roleName)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return new Response<string>(System.Net.HttpStatusCode.NotFound, "User not found");

        if (!await roleManager.RoleExistsAsync(roleName))
            return new Response<string>(System.Net.HttpStatusCode.NotFound, "Role not found");

        var result = await userManager.AddToRoleAsync(user, roleName);
        if (!result.Succeeded)
            return new Response<string>(System.Net.HttpStatusCode.BadRequest, result.Errors.Select(e => e.Description).ToList());

        return new Response<string>(System.Net.HttpStatusCode.OK, "Role assigned");
    }
}
