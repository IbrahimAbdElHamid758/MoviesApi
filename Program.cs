using Microsoft.EntityFrameworkCore;
using MoviesApi.Models;
using MoviesApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("DefualtConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => { 
   options.UseSqlServer(connectionString);
});
builder.Services.AddControllers();

// Register HttpClient for TicketService with base URL from configuration
builder.Services.AddHttpClient<ITicketService, TicketService>(client =>
{
    var baseUrl = builder.Configuration["CartsService:BaseUrl"]
        ?? "https://carts.gph.gov.sa/CartsService";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
