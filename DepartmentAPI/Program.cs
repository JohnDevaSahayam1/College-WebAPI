using DepartmentAPI.Common;
using DepartmentAPI.Data;
using DepartmentAPI.Services.IService;
using DepartmentAPI.Services.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

#region Configure CORS
builder.Services.AddCors(Options =>
{
    Options.AddPolicy("AllowOrgins",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});
#endregion 

#region Configure Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(Options=>Options.UseSqlServer(connectionString));

#endregion

#region Configure AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

#endregion

#region Configure serilog   

builder.Host.UseSerilog((context, config) =>
{
    config.WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day);

    if (context.HostingEnvironment.IsProduction()==false)
    {
        config.WriteTo.Console();
    }
    
});

#endregion

#region Configure Dependency Injection
builder.Services.AddTransient(typeof(IGenericService<>),typeof(GenericService<>));
builder.Services.AddTransient<IDepartmentService, DepartmentService>();
builder.Services.AddTransient<ISectionService, SectionService>();

#endregion

builder.Services.AddControllers();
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

app.UseCors("AllowOrgins");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
