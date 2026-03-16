using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ApplicationDbContext context, ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(CategoryInsertDto dto)
    {
        try
        {
            var category = new Category { Name = dto.Name };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Category created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create category failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create category failed");
        }
    }

    public async Task<Response<CategoryGetDto>> GetByIdAsync(int id)
    {
        var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
            return new Response<CategoryGetDto>(HttpStatusCode.NotFound, "Category not found");

        return new Response<CategoryGetDto>(HttpStatusCode.OK, "OK", new CategoryGetDto
        {
            Id = category.Id,
            Name = category.Name
        });
    }

    public async Task<PagedResult<CategoryGetDto>> GetAllAsync(PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        var query = _context.Categories.AsNoTracking().OrderBy(c => c.Id);
        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new CategoryGetDto { Id = c.Id, Name = c.Name })
            .ToListAsync();

        return new PagedResult<CategoryGetDto>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateAsync(int id, CategoryUpdateDto dto)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return new Response<string>(HttpStatusCode.NotFound, "Category not found");

        category.Name = dto.Name;
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Category updated");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return new Response<string>(HttpStatusCode.NotFound, "Category not found");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Category deleted");
    }
}
