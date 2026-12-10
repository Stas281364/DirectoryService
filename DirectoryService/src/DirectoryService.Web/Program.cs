using DirectoryService.Application;
using DirectoryService.Application.Abstractions;
using DirectoryService.Application.Locations;
using DirectoryService.Application.Departments.CreateDepartment;
using DirectoryService.Infrastructure.Postgres;
using DirectoryService.Infrastructure.Postgres.DepartmentRepository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

/*// Add services to the container.

//Они добавляются в AddProgramDependencies
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();*/



//AddDbContext or AddScoped
// ! в конце - для exception если не будет указана строка подключения
builder.Services.AddScoped<DirectoryServiceDbContext>(_ => 
    new DirectoryServiceDbContext(builder.Configuration.GetConnectionString("DsServiceDb")!));

//Регистрация моих сервися в dependencyInjection
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<ICommandHandler<Guid, CreateDepartmentCommand>, CreateDepartmentHandler>();
builder.Services.AddProgramDependencies();


//Здесь я говорю DI что подаставить (какой объект класса) когда заходит речь про ILocationRepository
builder.Services.AddScoped<ILocationRepository, LocationRepository>(); //Для EF core реализации
//builder.Services.AddScoped<ILocationRepository, NpgSqlLocationRepositoryDapper>(); //Для Dapper реализации



builder.Services.AddSingleton<INpgSqlConnectionFactoryDapper, NpgSqlConnectionFactoryDapper>(); //Для Dapper реализации
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "DirectoryService API v1"));
}

app.MapControllers();

app.Run();