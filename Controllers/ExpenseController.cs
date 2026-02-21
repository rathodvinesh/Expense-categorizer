using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smart_Expense_Categorizer_API.Model.DTO;
using Smart_Expense_Categorizer_API.Service;

namespace Smart_Expense_Categorizer_API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class ExpenseController : Controller
    {
        private readonly IExpenseService _expenseService;
        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] ExpenseDTO expense)
        {
            if (expense == null) {
                return BadRequest("Expense data is required.");
            }
            if(string.IsNullOrWhiteSpace(expense.Description)) {
                return BadRequest("Description is required.");
            }
            if (expense.Amount <= 0) {
                return BadRequest("Amount must be greater than zero.");
            }
            var result = await _expenseService.CreateExpenseAsync(expense);
            return CreatedAtAction(nameof(GetExpenseById), new { id = result.Id }, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            var expense = await _expenseService.GetExpenseByIdAsync(id);
            if (expense == null)
                return NotFound();
            return Ok(expense);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllExpenses()
        {
            var expenses = await _expenseService.GetAllExpensesAsync();
            return Ok(expenses);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateExpense(int id, [FromBody] ExpenseDTO expense)
        {
            if (expense == null)
                return BadRequest("Expense data is required.");

            var updated = await _expenseService.UpdateExpenseAsync(id, expense);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var result = await _expenseService.DeleteExpenseAsync(id);
            if (result == "Expense not found.")
                return NotFound(new { message = result });

            return Ok(new { message = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetExpenseSummary()
        {
            var summaryJson = await _expenseService.GetExpenseSummary();
            return Content(summaryJson, "application/json");
        }
    }
}
