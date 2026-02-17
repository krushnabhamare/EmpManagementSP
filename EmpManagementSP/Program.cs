using EmployeeManagement.API.Repositories;
using EmployeeManagement.API.Repositories.Interfaces;
using EmployeeManagement.API.Services;
using EmployeeManagement.API.Services.Interfaces;
using EmpManagementSP.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1️⃣ Register DbContext
builder.Services.AddDbContext<EmployeeManagementContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("condb")));

// 2️⃣ Register Repository and Service (Dependency Injection)
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// 3️⃣ Add Controllers
builder.Services.AddControllers();

// 4️⃣ Add Swagger / OpenAPI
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
