using Microsoft.EntityFrameworkCore;
using Task_Management_System.DataBaseContext;
using Task_Management_System.Repository;
using AutoMapper; // Ensure this namespace is included  
// Add this namespace for AddAutoMapper extension  

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.  

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle  
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(Program)); // This requires the AutoMapper.Extensions.Microsoft.DependencyInjection package  

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();

// Configuration for the connection with database  
string? con = builder.Configuration.GetConnectionString("ConnectionDb");
builder.Services.AddDbContext<DatabaseContextFile>(option =>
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
