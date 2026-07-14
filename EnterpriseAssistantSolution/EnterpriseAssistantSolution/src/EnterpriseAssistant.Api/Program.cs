using EnterpriseAssistant.Api.Agents;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<EnterpriseAgent>();
var app = builder.Build();
app.MapGet("/health",()=>"OK");
app.Run();
