using LoanApproval.Models;

namespace LoanApproval.Strategies;

/// <summary>
/// Loan decision strategy for salaried employees.
/// Uses credit score thresholds to determine approval and interest rates.
/// </summary>
public class SalariedLoanStrategy : ILoanDecisionStrategy
{
    /// <summary>
    /// Evaluates a loan request from a salaried applicant.
    /// </summary>
    /// <remarks>
    /// Decision logic:
    /// - Credit score &lt; 600: Rejected (insufficient credit)
    /// - Credit score 600-749: Approved at 12.0% interest
    /// - Credit score ≥ 750: Approved at 7.5% interest (excellent profile)
    /// </remarks>
    public LoanDecision Evaluate(LoanRequest request)
    {
        if (request.CreditScore >= 750)
            return new LoanDecision(request.ApplicantId, "APPROVED", 7.5m, "Excellent profile");

        if (request.CreditScore >= 600)
            return new LoanDecision(request.ApplicantId, "APPROVED", 12.0m, "Standard profile");

        return new LoanDecision(request.ApplicantId, "REJECTED", null, "Credit score too low");
    }

    /// <summary>
    /// Determines whether this strategy handles salaried employment.
    /// </summary>
    public bool Supports(string employmentStatus)
    {
        return employmentStatus?.Equals("SALARIED", StringComparison.OrdinalIgnoreCase) ?? false;
    }
}
