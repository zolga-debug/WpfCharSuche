using WpfCharSuche.Api.Services;
using WpfCharSuche.Api.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();

builder.Services.AddSingleton<PatternCounter>();

var app = builder.Build();
app.UseCors(policy =>
    policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader()
);

app.MapPost("/count", (SearchRequest request, PatternCounter counter) =>
{
    var text = request.Text ?? "";
    var pattern = request.Pattern ?? "";

    if (request.IgnoreCase)
    {
        text = text.ToLower();
        pattern = pattern.ToLower();
    }


    int count = counter.CountPattern(text, pattern);

    return Results.Ok(new { count });
});
app.Run();
