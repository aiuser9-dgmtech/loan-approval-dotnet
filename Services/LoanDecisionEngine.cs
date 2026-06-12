using LoanApproval.Models;
using LoanApproval.Strategies;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Services;

/// <summary>
/// Engine that selects and applies the appropriate loan decision strategy based on employment status.
/// </summary>
public class LoanDecisionEngine
{
    private readonly IEnumerable<ILoanDecisionStrategy> _strategies;
    private readonly ILogger<LoanDecisionEngine> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoanDecisionEngine"/> class.
    /// </summary>
    /// <param name="strategies">Collection of available loan decision strategies.</param>
    /// <param name="logger">Logger for recording strategy selection and evaluation.</param>
    public LoanDecisionEngine(IEnumerable<ILoanDecisionStrategy> strategies, ILogger<LoanDecisionEngine> logger)
    {
        _strategies = strategies;
        _logger = logger;
    }

    /// <summary>
    /// Evaluates a loan request by selecting and applying the appropriate strategy.
    /// </summary>
    /// <param name="request">The loan request to evaluate.</param>
    /// <returns>A <see cref="LoanDecision"/> containing the evaluation result.</returns>
    /// <remarks>
    /// Strategy selection logic:
    /// 1. Iterates through available strategies to find one that supports the employment status.
    /// 2. If a matching strategy is found, delegates evaluation to it.
    /// 3. If no strategy matches, falls back to <see cref="DefaultLoanStrategy"/>.
    /// </remarks>
    public LoanDecision Evaluate(LoanRequest request)
    {
        _logger.LogInformation(
            "Evaluating loan for applicant {ApplicantId} with employment status {EmploymentStatus}",
            request.ApplicantId,
            request.EmploymentStatus ?? "not provided"
        );

        // Select the first strategy that supports the employment status
        var strategy = _strategies.FirstOrDefault(s => s.Supports(request.EmploymentStatus ?? string.Empty))
            ?? throw new InvalidOperationException("No strategy available to handle the loan request");

        _logger.LogInformation(
            "Selected strategy {StrategyType} for applicant {ApplicantId}",
            strategy.GetType().Name,
            request.ApplicantId
        );

        return strategy.Evaluate(request);
    }
}
