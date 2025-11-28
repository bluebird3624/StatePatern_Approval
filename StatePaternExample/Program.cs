using Microsoft.EntityFrameworkCore;
using StatePaternExample.DBMa;
using StatePaternExample.States.Enums.CoreInterfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
string connectionstring = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidDataException("Connection string 'DefauktConnection' not found");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionstring));

builder.Services.Scan(scan => scan
	.FromAssembliesOf(typeof(IStateInterFaceInterface<,>))
	.AddClasses(c => c.AssignableTo(typeof(IStateInterFaceInterface<,>)))
	.AsSelf()
	.WithTransientLifetime()
);

builder.Services.AddScoped<IWorkflowEngineInterface, WorkflowEngine>();

//for performance gains we can create a dictionary to hold the state types in DI and call RegisterAllStates on startup

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
