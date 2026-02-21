using Microsoft.EntityFrameworkCore;
using Smart_Expense_Categorizer_API.Data;
using Smart_Expense_Categorizer_API.Model;
using Smart_Expense_Categorizer_API.Model.DTO;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Smart_Expense_Categorizer_API.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly SECDbContext _context;
        public CategoryService(SECDbContext context)
        {
            _context = context;
        }
        public async Task<Category> CreateCategoryAsync(CategoryDTO category)
        {
            var categoryToAdd = new Category
            {
                Name = category.Name,
                Keywords = category.Keywords,
                CreatedAt = DateTime.UtcNow,
            };
            _context.Categories.Add(categoryToAdd);
            await _context.SaveChangesAsync();
            return categoryToAdd;
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null)
                return;

            _context.Categories.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Dictionary<string,int>> GetCategoryDic(string keyword)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            return category
                .SelectMany(c => c.Keywords.Split(',')
                    .Select(k => new { keyword = k.Trim().ToLower(), c.Id }))
                .GroupBy(x=> x.keyword)
                .ToDictionary(g => g.Key, g => g.First().Id);
        }

        public async Task<int?> GetCategoryBykeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return null;

            var trimmedKeyword = keyword.Trim().Split(' ',StringSplitOptions.RemoveEmptyEntries);

            var catDict = await GetCategoryDic(keyword);

            foreach (var item in trimmedKeyword)
            {
                if(catDict.TryGetValue(item.Trim().ToLower(), out var catId))
                {
                    return catId;
                }
            }

            return null;
        }

        public async Task<Category?> UpdateCategoryAsync(int id, CategoryDTO category)
        {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null)
                return null;

            existing.Name = category.Name;
            existing.Keywords = category.Keywords;

            _context.Categories.Update(existing);
            await _context.SaveChangesAsync();

            return existing;
        }
    }
}
