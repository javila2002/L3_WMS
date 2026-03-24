using L3_WMS.Shared.Code;
using L3_WMS.Shared.Code.Config;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Components;
using L3_WMS.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("L3_WMS", client =>
{
    client.BaseAddress = new Uri("https://localhost:7259/"); // URL del WebApi
});




// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.AddBlazorBootstrap();

// Add device-specific services used by the L3_WMS.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddSingleton<IUsuariosService, UsuariosService>();
builder.Services.AddSingleton<IAreasService, AreasService>();
builder.Services.AddSingleton<ICompaniaService, CompaniasService>();
builder.Services.AddSingleton<IRoleManagementService, RoleManagementService>();
//builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddSingleton<ISecurityManagementService, SecurityManagementService>();

//Session variables control
builder.Services.AddScoped<ISessionManager, SessionManager>();

//Config
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<EmailService>();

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
