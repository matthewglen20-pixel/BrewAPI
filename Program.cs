using BreweryApi;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

//Enabling CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

var app = builder.Build();

//CORs Middleware to allow requests from vue
app.UseCors("AllowVueApp");

app.MapGet("/api/breweries", async (string? city, string? state, string? postal, string? type, HttpClient httpClient) =>
{
    // Initialize the base external API URL
    var targetUrl = "https://api.openbrewerydb.org/v1/breweries?";

    // Append the location filter based on what the frontend sent
    if (!string.IsNullOrWhiteSpace(postal))
    {
        targetUrl += $"by_postal={postal.Trim()}";
    }
    else if (!string.IsNullOrWhiteSpace(state))
    {
        // Replace spaces with underscores for states like New York
        var formattedState = state.Trim().ToLower().Replace(" ", "_");
        targetUrl += $"by_state={formattedState}";
    }
    else if (!string.IsNullOrWhiteSpace(city))
    {
        // Replace spaces with underscores for cities like Kansas City or New York
        var formattedCity = city.Trim().ToLower().Replace(" ", "_");
        targetUrl += $"by_city={formattedCity}";
    }

    // Keep the type dropdown filter working dynamically alongside locations
    if (!string.IsNullOrWhiteSpace(type))
    {
        targetUrl += $"&by_type={type.Trim().ToLower()}";
    }

    targetUrl += "&per_page=15";

    try
    {
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("CsharpVueInterviewProject/1.0");
        var breweries = await httpClient.GetFromJsonAsync<List<Brewery>>(targetUrl);
        return Results.Ok(breweries);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem($"Error fetching data from downstream API: {ex.Message}");
    }
});

app.Run();
