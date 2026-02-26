using L3_WMS_API.DBContext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuracn de la cadena de conexin
var connectionString = builder.Configuration.GetConnectionString("DMSVisitorsMngmt");

// Inyeccin de dependencias para DbContext
builder.Services.AddDbContext<L3_WMSDBContext>(options =>
    options.UseSqlServer(connectionString));







builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
