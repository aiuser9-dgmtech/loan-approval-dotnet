using LoanApproval.Models;

namespace LoanApproval.Strategies;

/// <summary>
/// Default loan decision strategy for unknown or unspecified employment statuses.
/// Provides a safe fallback when no specific strategy matches.
/// </summary>
public class DefaultLoanStrategy : ILoanDecisionStrategy
{
    /// <summary>
    /// Evaluates a loan request with an unrecognized employment status.
    /// </summary>
    /// <remarks>
    /// Default behavior: Always rejects with a clear reason indicating unknown employment status.
    /// This ensures safe handling of edge cases without exposing validation errors to clients.
    /// </remarks>
    public LoanDecision Evaluate(LoanRequest request)
    {
        return new LoanDecision(
            request.ApplicantId,
            "REJECTED",
            null,
            $"Unknown employment status: {request.EmploymentStatus ?? "not provided"}"
        );
    }

    /// <summary>
    /// Determines whether this is the default fallback strategy.
    /// </summary>
    /// <remarks>
    /// Returns true for any employment status, making this a catch-all strategy.
    /// This strategy should be registered last so it is only selected when no other strategy matches.
    /// </remarks>
    public bool Supports(string employmentStatus)
    {
        return true; // Catch-all fallback
    }
}
