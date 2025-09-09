
using Project.Core.Repositories;
using Project.Core.Service;
using clothes_project;
using Project.Service;
using Project.Data.Repositories;
using Project.Data;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.




builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<ICoustomerService, CoustomerService>();
builder.Services.AddScoped<ICoustomerRepositories, CoustomerRepositories>();

builder.Services.AddScoped<ITurnService, TurnService>();
builder.Services.AddScoped<ITurnRepositories, TurnRepositories>();

builder.Services.AddScoped<IClothesService, ClothesService>();
builder.Services.AddScoped<IClothesRepositories, ClothesRepositories>();


builder.Services.AddDbContext<DataContex>();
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
