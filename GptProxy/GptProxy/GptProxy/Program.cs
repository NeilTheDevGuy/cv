using GptProxy.Application.Interfaces;
using GptProxy.Domain.Options;
using GptProxy.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var apiKey = builder.Configuration.GetSection(ChatGptOptions.ChatGpt).Get<ChatGptOptions>().ApiKey;

builder.Services.AddScoped<IChatGptService>(x => new ChatGptService(apiKey));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors(x => x
    .AllowAnyMethod()
    .AllowAnyHeader()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials());

app.MapControllers();

app.Run();
