using Smart_Expense_Categorizer_API.Model;
using Smart_Expense_Categorizer_API.Model.DTO;

namespace Smart_Expense_Categorizer_API.Service
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<Category> CreateCategoryAsync(CategoryDTO category);
        Task<Category?> UpdateCategoryAsync(int id, CategoryDTO category);
        Task DeleteCategoryAsync(int id);
        Task<int?> GetCategoryBykeyword(string keyword);
    }
}
