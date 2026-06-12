using LoanApproval.Models;

namespace LoanApproval.Strategies;

/// <summary>
/// Interface for loan decision strategies based on employment status.
/// Implementations encapsulate business rules for different employment types.
/// </summary>
public interface ILoanDecisionStrategy
{
    /// <summary>
    /// Evaluates a loan request and returns a decision.
    /// </summary>
    /// <param name="request">The loan request to evaluate.</param>
    /// <returns>A <see cref="LoanDecision"/> object containing the approval status and interest rate.</returns>
    LoanDecision Evaluate(LoanRequest request);

    /// <summary>
    /// Determines whether this strategy can handle the specified employment status.
    /// </summary>
    /// <param name="employmentStatus">The employment status to check (e.g., "SALARIED", "SELF_EMPLOYED").</param>
    /// <returns>True if this strategy supports the given employment status; otherwise, false.</returns>
    bool Supports(string employmentStatus);
}
