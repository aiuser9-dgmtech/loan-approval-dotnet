using LoanApproval.Models;

namespace LoanApproval.Strategies;

/// <summary>
/// Loan decision strategy for self-employed applicants.
/// Applies stricter credit score requirements than salaried employees.
/// </summary>
public class SelfEmployedLoanStrategy : ILoanDecisionStrategy
{
    /// <summary>
    /// Evaluates a loan request from a self-employed applicant.
    /// </summary>
    /// <remarks>
    /// Decision logic:
    /// - Credit score &lt; 650: Rejected (higher threshold for self-employed)
    /// - Credit score 650-749: Approved at 15.0% interest (elevated risk)
    /// - Credit score ≥ 750: Approved at 10.0% interest
    /// </remarks>
    public LoanDecision Evaluate(LoanRequest request)
    {
        if (request.CreditScore >= 750)
            return new LoanDecision(request.ApplicantId, "APPROVED", 10.0m, "Excellent profile - self employed");

        if (request.CreditScore >= 650)
            return new LoanDecision(request.ApplicantId, "APPROVED", 15.0m, "Acceptable profile - elevated risk for self employed");

        return new LoanDecision(request.ApplicantId, "REJECTED", null, "Credit score too low for self employed");
    }

    /// <summary>
    /// Determines whether this strategy handles self-employed status.
    /// </summary>
    public bool Supports(string employmentStatus)
    {
        return employmentStatus?.Equals("SELF_EMPLOYED", StringComparison.OrdinalIgnoreCase) ?? false;
    }
}
