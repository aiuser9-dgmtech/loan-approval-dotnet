using LoanApproval.Models;
using Microsoft.Extensions.Logging;

namespace LoanApproval.Services;

/// <summary>
/// Service that orchestrates loan approvals by delegating to the loan decision engine.
/// </summary>
public class LoanApprovalService
{
    private readonly LoanDecisionEngine _engine;
    private readonly ILogger<LoanApprovalService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoanApprovalService"/> class.
    /// </summary>
    /// <param name="engine">The loan decision engine used to evaluate requests.</param>
    /// <param name="logger">Logger for service operations.</param>
    public LoanApprovalService(LoanDecisionEngine engine, ILogger<LoanApprovalService> logger)
    {
        _engine = engine;
        _logger = logger;
    }

    /// <summary>
    /// Evaluates a loan request by delegating to the decision engine.
    /// </summary>
    /// <param name="request">The loan request to evaluate.</param>
    /// <returns>A <see cref="LoanDecision"/> containing the evaluation result.</returns>
    public LoanDecision Evaluate(LoanRequest request)
    {
        return _engine.Evaluate(request);
    }
}