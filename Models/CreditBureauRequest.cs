using System.ComponentModel.DataAnnotations;

namespace LoanApproval.Models;

public class CreditBureauRequest
{
    [Required]
    [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN format")]
    public string PanNumber { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(CIBIL|EXPERIAN|CRIF)$", ErrorMessage = "Must be CIBIL, EXPERIAN, or CRIF")]
    public string BureauName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Consent token is mandatory")]
    public string ConsentToken { get; set; } = string.Empty;
}