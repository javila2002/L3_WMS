using L3_WMS_API.DBContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using L3_WMS_Models.Config;
using L3_WMS.Shared.Code;

var builder = WebApplication.CreateBuilder(args);

// Configuracn de la cadena de conexin
var connectionString = builder.Configuration.GetConnectionString("DMSVisitorsMngmt");

// Inyeccin de dependencias para DbContext
builder.Services.AddDbContext<L3_WMSDBContext>(options =>
     options.UseSqlServer(connectionString)   
    );

builder.Services.AddControllers();
builder.Services.AddControllers(options =>
    {
        options.ModelMetadataDetailsProviders.Add(new L3_WMS_API.Helpers.TarjaCreadaPorValidationProvider());
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

//AppSettings
builder.Services.Configure<FirebaseSettings>(builder.Configuration.GetSection("FirebaseSettings"));
builder.Services.Configure<OnPremServerSettings>(builder.Configuration.GetSection("OnPremServerSettings"));
builder.Services.Configure<FileShareSettings>(builder.Configuration.GetSection("FileShareSettings"));

builder.Services.AddTransient<CloudFileManager>();
builder.Services.AddScoped<L3_WMS_API.Services.DashboardService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    L3_WMSDBContext context = scope.ServiceProvider.GetRequiredService<L3_WMSDBContext>();
    //context.Database.Migrate();
}
    
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
