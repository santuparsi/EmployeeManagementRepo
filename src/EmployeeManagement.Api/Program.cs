using EmployeeManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<EmployeeStore>();
builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapGet("/", (IConfiguration config) => Results.Ok(new
{
    application = "EmployeeManagement",
    message = config["Training:Message"],
    environment = app.Environment.EnvironmentName
}));
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
