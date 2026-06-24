using Microsoft.EntityFrameworkCore;
using InvoiceBackend.Data;

var builder = WebApplication.CreateBuilder(args);

const string AngularCorsPolicy = "AngularDevPolicy";

builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<InvoiceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseCors(AngularCorsPolicy);

app.UseAuthorization();
app.MapControllers();

app.Run();