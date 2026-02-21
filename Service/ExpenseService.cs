using Microsoft.EntityFrameworkCore;
using Smart_Expense_Categorizer_API.Data;
using Smart_Expense_Categorizer_API.Model;
using Smart_Expense_Categorizer_API.Model.DTO;
using System.Text.Json;

namespace Smart_Expense_Categorizer_API.Service
{
    public class ExpenseService : IExpenseService
    {
        private readonly SECDbContext _context;
        private readonly ICategoryService _categoryService;
        public ExpenseService(SECDbContext context, ICategoryService categoryService)
        {
            _context = context;
            _categoryService = categoryService;
        }


        public async Task<Expense> CreateExpenseAsync(ExpenseDTO expense)
        {
            var newExpense = new Expense
            {
                Description = expense.Description,
                Amount = expense.Amount,
                ExpenseDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            var catId = await _categoryService.GetCategoryBykeyword(expense.Description);

            if (catId != 0)
            {
                newExpense.CategoryId = catId;
            }

            _context.Expenses.Add(newExpense);
            await _context.SaveChangesAsync();
            return newExpense;
        }

        public async Task<string?> DeleteExpenseAsync(int id)
        {
            var expense = await GetExpenseByIdAsync(id);
            if (expense == null)
            {
                return "Expense not found.";
            }
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            return "Deleted successfully.";
        }

        public async Task<IEnumerable<Expense?>> GetAllExpensesAsync()
        {
            return await _context.Expenses
                 .OrderByDescending(e => e.ExpenseDate)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<Expense?> GetExpenseByIdAsync(int id)
        {
            return await _context.Expenses
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<string> GetExpenseSummary()
        {
            //var expenses = await GetAllExpensesAsync();
            //var categories = await _category_service.GetAllCategoriesAsync();

            var summary = _context.Set<SummaryDTO>().FromSqlInterpolated(@$"
                SELECT 
                    c.Name AS Name, 
                    SUM(e.Amount) AS Total
                FROM Expenses e
                LEFT JOIN Categories c ON e.CategoryId = c.Id
                GROUP BY c.Name");

            return JsonSerializer.Serialize(await summary.ToListAsync());
        }

        public async Task<Expense?> UpdateExpenseAsync(int id, ExpenseDTO expense)
        {
            var existing = await GetExpenseByIdAsync(id);
            if (existing == null)
            {
                return null;
            }

            existing.Description = expense.Description;
            existing.Amount = expense.Amount;

            var catId = await _categoryService.GetCategoryBykeyword(expense.Description);
            if (catId != 0)
            {
                existing.CategoryId = catId;
            }
            else
            {
                existing.CategoryId = null;
            }

            _context.Expenses.Update(existing);
            await _context.SaveChangesAsync();

            return existing;
        }
    }
}
