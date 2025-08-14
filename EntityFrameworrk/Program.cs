using EntityFramework.Services;
using EntityFrameworrk.DataAccessLayer;
using EntityFrameworrk.Repository;
using Microsoft.EntityFrameworkCore;
 // Add this using directive

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IRegisterRepository, RegisterRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IloginRepository, LoginRepositry>();
string? con = builder.Configuration.GetConnectionString("Connection");

builder.Services.AddDbContext<RegisterDBContext>(option =>
{
    option.UseSqlServer(con);
});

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
