using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;

namespace JobSeeker_Suyal.Data.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync();
    Task<IReadOnlyList<CategoryStat>> GetWithOpenJobCountsAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
}
