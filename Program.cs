using LoanApproval.Models;
using LoanApproval.Services;
using LoanApproval.Strategies;
using LoanApproval.Middleware;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register loan decision strategies
builder.Services.AddScoped<ILoanDecisionStrategy, SalariedLoanStrategy>();
builder.Services.AddScoped<ILoanDecisionStrategy, SelfEmployedLoanStrategy>();
builder.Services.AddScoped<ILoanDecisionStrategy, DefaultLoanStrategy>();

// Register decision engine and approval service
builder.Services.AddScoped<LoanDecisionEngine>();
builder.Services.AddScoped<LoanApprovalService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Request logging for loan endpoints (logs after response is committed)
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapPost("/api/loans/evaluate", (LoanRequest request, LoanApprovalService service) =>
{
    var validationResults = new List<ValidationResult>();
    var context = new ValidationContext(request);
    if (!Validator.TryValidateObject(request, context, validationResults, validateAllProperties: true))
    {
        var errors = new Dictionary<string, string[]>();
        foreach (var vr in validationResults)
        {
            var member = vr.MemberNames.FirstOrDefault() ?? string.Empty;
            if (!errors.ContainsKey(member))
                errors[member] = new[] { vr.ErrorMessage ?? string.Empty };
            else
                errors[member] = errors[member].Concat(new[] { vr.ErrorMessage ?? string.Empty }).ToArray();
        }

        return Results.ValidationProblem(errors);
    }

    var decision = service.Evaluate(request);
    return Results.Ok(decision);
})
.WithName("EvaluateLoan");

app.Run();