using Infrastructure.Data;
using Infrastructure.DIConfiguration;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CDCConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        //policy.WithOrigins("http://localhost:5173") // 👈 your frontend URL
        //      .AllowAnyMethod()
        //      .AllowAnyHeader();
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();

    });
});
ConfigureServices(builder.Services);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();

// === Local function keeps Program.cs tidy ===
void ConfigureServices(IServiceCollection services)
{
    // Your existing module call
    ServicesModule.Register(services);


}

