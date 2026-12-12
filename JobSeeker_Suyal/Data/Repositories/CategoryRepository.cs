using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Data.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CategoryStat>> GetWithOpenJobCountsAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryStat(
                c,
                c.Jobs.Count(j => j.IsActive && j.Deadline >= today)))
            .ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id) =>
        _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> ExistsAsync(int id) =>
        _context.Categories.AnyAsync(c => c.Id == id);
}
