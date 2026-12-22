using DemoApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "DevSecOps demo API is running");

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/discount", (decimal price, decimal percent) =>
{
    if (price < 0 || percent < 0 || percent > 100)
        return Results.BadRequest("Invalid price or percent");

    return Results.Ok(new { finalPrice = DiscountCalculator.Apply(price, percent) });
});

app.Run();