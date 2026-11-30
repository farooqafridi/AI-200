var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//app.MapPost("/api/payments", (PaymentRequest request) =>
//{
//    return Results.Ok(new
//    {
//        PaymentId = Guid.NewGuid(),
//        OrderId = request.OrderId,
//        Amount = request.Amount,
//        Currency = request.Currency,
//        Status = "Success",
//        Message = "Payment processed successfully"
//    });
//});

app.MapGet("/api/payments/test", () =>
{
    return Results.Ok(new
    {
        Status = "Success",
        Message = "Payment API is working",
        TransactionId = Guid.NewGuid()
    });
});



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseSwagger();
app.UseSwaggerUI();

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


public record PaymentRequest(
    string OrderId,
    string CustomerId,
    decimal Amount,
    string Currency,
    string PaymentMethod
);