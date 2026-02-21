namespace Smart_Expense_Categorizer_API.Model.DTO
{
    public class SummaryDTO
    {
        public string Name { get; set; }
        public Decimal Total { get; set; } = Decimal.Zero;
    }
}
