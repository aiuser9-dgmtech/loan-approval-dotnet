using System.ComponentModel.DataAnnotations;

namespace LoanApproval.Models;

public class ApplicantProfileRequest
{
    [Required(ErrorMessage = "Applicant ID is required")]
    public string ApplicantId { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN format")]
    public string PanNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string EmailAddress { get; set; } = string.Empty;

    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid Indian mobile number")]
    public string MobileNumber { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal? NetWorth { get; set; }

    [Range(0, int.MaxValue)]
    public int? Dependents { get; set; }
}