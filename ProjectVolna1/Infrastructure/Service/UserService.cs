using System.Net;
using Domain.Common;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IJwtTokenService jwtTokenService,
        ILogger<UserService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<Response<string>> RegisterAsync(UserInsertDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return new Response<string>(HttpStatusCode.BadRequest, "Email and password are required");

        var exists = await _userManager.FindByEmailAsync(dto.Email);
        if (exists != null)
            return new Response<string>(HttpStatusCode.BadRequest, "User already exists");

        var role = string.IsNullOrWhiteSpace(dto.Role) ? "User" : dto.Role.Trim();
        if (!await _roleManager.RoleExistsAsync(role))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(role));
            if (!roleResult.Succeeded)
                return new Response<string>(HttpStatusCode.BadRequest, roleResult.Errors.Select(e => e.Description).ToList());
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
            return new Response<string>(HttpStatusCode.BadRequest, createResult.Errors.Select(e => e.Description).ToList());

        var addRoleResult = await _userManager.AddToRoleAsync(user, role);
        if (!addRoleResult.Succeeded)
            return new Response<string>(HttpStatusCode.BadRequest, addRoleResult.Errors.Select(e => e.Description).ToList());

        return new Response<string>(HttpStatusCode.OK, "User registered");
    }

    public async Task<Response<string>> LoginAsync(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return new Response<string>(HttpStatusCode.BadRequest, "Email and password are required");

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return new Response<string>(HttpStatusCode.NotFound, "User not found");

        var valid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!valid)
            return new Response<string>(HttpStatusCode.Unauthorized, "Invalid credentials");

        var token = await _jwtTokenService.GenerateTokenAsync(user);
        return new Response<string>(HttpStatusCode.OK, "Login successful", token);
    }

    public async Task<Response<UserGetDto>> GetByIdAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new Response<UserGetDto>(HttpStatusCode.NotFound, "User not found");

        return new Response<UserGetDto>(HttpStatusCode.OK, "OK", await Map(user));
    }

    public async Task<PagedResult<UserGetDto>> GetAllAsync(UserFilterDto filter, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        IQueryable<ApplicationUser> query = _userManager.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
            query = query.Where(u => u.FullName.Contains(filter.FullName));

        if (!string.IsNullOrWhiteSpace(filter.Email))
            query = query.Where(u => u.Email != null && u.Email.Contains(filter.Email));

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        var items = new List<UserGetDto>(users.Count);
        foreach (var user in users)
        {
            var mapped = await Map(user);
            if (string.IsNullOrWhiteSpace(filter.Role) || string.Equals(mapped.Role, filter.Role, StringComparison.OrdinalIgnoreCase))
                items.Add(mapped);
        }

        var total = await query.CountAsync();
        return new PagedResult<UserGetDto>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateAsync(string userId, UserUpdateDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new Response<string>(HttpStatusCode.NotFound, "User not found");

        user.FullName = dto.FullName;
        user.Email = dto.Email;
        user.UserName = dto.Email;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            _logger.LogWarning("User update failed for {UserId}", userId);
            return new Response<string>(HttpStatusCode.BadRequest, result.Errors.Select(e => e.Description).ToList());
        }

        return new Response<string>(HttpStatusCode.OK, "User updated");
    }

    public async Task<Response<string>> DeleteAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new Response<string>(HttpStatusCode.NotFound, "User not found");

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return new Response<string>(HttpStatusCode.BadRequest, result.Errors.Select(e => e.Description).ToList());

        return new Response<string>(HttpStatusCode.OK, "User deleted");
    }

    private async Task<UserGetDto> Map(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        return new UserGetDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? string.Empty,
            CreatedAt = user.CreatedAt
        };
    }
}
