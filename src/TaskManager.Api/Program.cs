using TaskManager.Application;
using TaskManager.Application.Ports;
using TaskManager.Infrastructure;
using TaskManager.Api;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Composition root: the ONLY place that knows concrete classes.
// Adapters in -> application -> adapters out.
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
builder.Services.AddSingleton<ITaskManager, TaskManagerService>();

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "TaskManager API";
    options.Theme = ScalarTheme.Saturn;
});
app.MapTaskEndpoints();

// Landing on the bare host opens the API UI instead of a 404.
app.MapGet("/", () => Results.Redirect("/scalar/v1", permanent: false))
   .ExcludeFromDescription();

app.Run();
