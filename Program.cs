using LoanApproval.Models;
using LoanApproval.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<LoanApprovalService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/api/loans/evaluate", (LoanRequest request, LoanApprovalService service) =>
{
    var decision = service.Evaluate(request);
    return Results.Ok(decision);
})
.WithName("EvaluateLoan");

app.Run();