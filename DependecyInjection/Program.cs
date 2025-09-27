var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


//builder.Services.AddScoped<IRandomNumberService, RandomNumberService>();
builder.Services.AddSingleton<IRandomNumberService, RandomNumberService>();
//builder.Services.AddTransient<IRandomNumberService, RandomNumberService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");


app.MapGet("/randomwithoutdi", () =>
{
    RandomNumberService randomNumberService = new RandomNumberService();
    int res = randomNumberService.GetRandomNumber();
    return Results.Ok(new { RandomNumber = res });
}).WithName("GetRandomNumberWithoutDI");




app.MapGet("/randomwithScopedDI", (IRandomNumberService randomNumberService1, IRandomNumberService randomNumberService2) =>
{

    int res1 = randomNumberService1.GetRandomNumber();
    int res2 = randomNumberService2.GetRandomNumber();

    return Results.Ok(new
    {
        RandomNumber1 = res1,
        RandomNumber2 = res2
    });
}).WithName("GetrandomwithScopedDI");

app.MapGet("/randomwithSingletonDI", (IRandomNumberService randomNumberService1, IRandomNumberService randomNumberService2) =>
{

    int res1 = randomNumberService1.GetRandomNumber();
    int res2 = randomNumberService2.GetRandomNumber();

    return Results.Ok(new
    {
        RandomNumber1 = res1,
        RandomNumber2 = res2
    });
}).WithName("GetrandomwithSingletonDI");


app.MapGet("/randomwithTransientDI", (IRandomNumberService randomNumberService1, IRandomNumberService randomNumberService2) =>
{

    int res1 = randomNumberService1.GetRandomNumber();
    int res2 = randomNumberService2.GetRandomNumber();

    return Results.Ok(new
    {
        RandomNumber1 = res1,
        RandomNumber2 = res2
    });
}).WithName("GetrandomwithTransientDI");
 



app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
