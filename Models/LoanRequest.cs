using System.ComponentModel.DataAnnotations;

namespace LoanApproval.Models;

public class LoanRequest
{
    [Required(ErrorMessage = "Applicant ID is required")]
    public string ApplicantId { get; set; } = string.Empty;

    [Required]
    [Range(10000, 5000000)]
    public decimal RequestedAmount { get; set; }

    [Required]
    [Range(300, 900)]
    public int CreditScore { get; set; }

    [Range(0, double.MaxValue)]
    public decimal AnnualIncome { get; set; }

    public string EmploymentStatus { get; set; } = string.Empty;
}