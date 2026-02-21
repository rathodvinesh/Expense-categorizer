using Smart_Expense_Categorizer_API.Model;
using Smart_Expense_Categorizer_API.Model.DTO;

namespace Smart_Expense_Categorizer_API.Service
{
    public interface IExpenseService
    {
        Task<IEnumerable<Expense?>> GetAllExpensesAsync();
        Task<Expense?> GetExpenseByIdAsync(int id);
        Task<Expense> CreateExpenseAsync(ExpenseDTO expense);
        Task<Expense?> UpdateExpenseAsync(int id, ExpenseDTO expense);
        Task<string?> DeleteExpenseAsync(int id);

        Task<string> GetExpenseSummary();
    }
}
