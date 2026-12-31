using BlazorBootstrap; // Add the correct using directive for the intended AddBlazorBootstrap extension method
using L3_WMS.Shared.Code;
using L3_WMS.Shared.Code.Config;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Components;
using L3_WMS.Web.Services;
using L3_WMS_Models;
using L3_WMS_Models.Config;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("L3_WMS", client =>
{
    client.BaseAddress = new Uri("http://localhost:5170/"); // URL del WebApi
});

builder.Services.AddHttpClient<DashboardApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5170/"); // URL del WebApi
});

// Registra todos los validadores autom�ticamente



// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddBlazorBootstrap();

builder.Services.BlazorColumnGridAdvWorks();


// Add device-specific services used by the L3_WMS.Shared project
builder.Services.AddScoped<IFormFactor, FormFactor>();
builder.Services.AddScoped<IUsuariosService, UsuariosService>();
builder.Services.AddScoped<IAreasService, AreasService>();
builder.Services.AddScoped<ICompaniaService, CompaniasService>();
builder.Services.AddScoped<IRoleManagementService, RoleManagementService>();
builder.Services.AddScoped<IRoleService, RoleManagementService>();
builder.Services.AddScoped<IProductosService, ProductosService>();
builder.Services.AddScoped<IItemEstadoService, ItemEstadoService>();
builder.Services.AddScoped<IClasificacionService, ClasificacionService>();
builder.Services.AddScoped<IAlmacenesService, AlmacenesService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<IEmbalajesService, EmbalajesService>();
builder.Services.AddScoped<IInventarioItemsService, InventarioItemsService>();
builder.Services.AddScoped<ISecurityManagementService, SecurityManagementService>();
builder.Services.AddScoped<ITransportistasService, TransportistasService>();
builder.Services.AddScoped<IOperadoresService, OperadoresService>();
builder.Services.AddScoped<IVehiculosService, VehiculosService>();
builder.Services.AddScoped<ITarjaTipoOperacionService, TarjaTipoOperacionService>();
builder.Services.AddScoped<ITarjaCommentsService, TarjaCommentsService>();
builder.Services.AddScoped<ITarjaSolicitudService, TarjaSolicitudService>();
builder.Services.AddScoped<IDeliveryContextService, DeliveryContextService>();
builder.Services.AddScoped<ILoteService, LoteService>();
builder.Services.AddScoped<IFoliosService, FoliosService>();
//builder.Services.AddScoped<IFileManagementService, FileManagementService>();//Cloud not used for the time being
builder.Services.AddScoped<IFileManagementOnPremService, FileManagementOnPremService>();
builder.Services.AddScoped<INotificationManagement, NotificationManagement>();
builder.Services.AddScoped<INotificationClient, NotificationClient>();
builder.Services.AddScoped<IIdentificadoresService, IdentificadoresService>();
builder.Services.AddScoped<IEmbarquesService, EmbarquesService>();
builder.Services.AddScoped<ITarjasService, TarjasService>();
builder.Services.AddScoped<TarjasSalidaGridService>();
builder.Services.AddScoped<IEspaciosService, EspaciosService>();
builder.Services.AddScoped<IInventoryTransactionsService, InventoryTransactionsService>();
builder.Services.AddScoped<IInventoryBatchFileService, InventoryBatchFileService>();


//Session variables control
builder.Services.AddScoped<ISessionManager, SessionManager>();
builder.Services.AddScoped<UserSession>();
builder.Services.AddScoped<L3_WMS.Shared.Services.ModuleStateService>();

//builder.Services.AddValidation();

//Config
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<EmailService>();
builder.Services.Configure<FirebaseSettings>(builder.Configuration.GetSection("FirebaseSettings"));
builder.Services.Configure<FileShareSettings>(builder.Configuration.GetSection("FileShareSettings"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}



app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(L3_WMS.Shared._Imports).Assembly);

app.Run();
