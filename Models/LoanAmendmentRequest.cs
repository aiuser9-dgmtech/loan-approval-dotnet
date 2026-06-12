using System.ComponentModel.DataAnnotations;

namespace LoanApproval.Models;

public class LoanAmendmentRequest
{
    [Required(ErrorMessage = "Application ID is required")]
    public string ApplicationId { get; set; } = string.Empty;

    [Required]
    [Range(10000, 5000000)]
    public decimal NewRequestedAmount { get; set; }

    public string Reason { get; set; } = string.Empty;
}