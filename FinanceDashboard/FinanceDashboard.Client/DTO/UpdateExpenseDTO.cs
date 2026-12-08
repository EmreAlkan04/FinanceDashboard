using System.ComponentModel.DataAnnotations;

namespace FinanceDashboard.Client.DTO
{
    /// <summary>
    /// What a caller sends to PUT an existing expense.
    /// Category and Date are fixed once created, so they aren't here.
    /// Expense is nullable: omitting it leaves the stored value unchanged.
    /// </summary>
    public class UpdateExpenseDTO
    {
        [Range(0, double.MaxValue)]
        public double? Expense { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }
    }
}
