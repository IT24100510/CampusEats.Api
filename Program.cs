using CampusEats.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// MUST HAVE THESE TWO:
builder.Services.AddControllers(); 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IMenuService, MenuService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

// MUST HAVE THIS:
app.MapControllers(); 

app.Run();