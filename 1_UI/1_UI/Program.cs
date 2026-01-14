using _1_UI.Areas;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

#region Static Assets Configuration

//builder.WebHost.UseUrls(builder.Configuration.GetValue<string>("GeneralConfigs:ApplicationUrls") ??
//    throw new KeyNotFoundException("Ip not found into AppSettings.json"));


#endregion

#region Area Services Registration

DependencyInjectionConfig.AddAreaServices(builder.Services);
DependencyInjectionConfig.ConfigureAreaOptions(builder.Services, builder.Configuration);

#endregion


var app = builder.Build();

#region Default Culture Configuration

CultureInfo cultureInfo = new(app.Configuration.GetValue<string>("GeneralConfigs:CultureSettings:DefaultCulture") ??
    throw new KeyNotFoundException("DefaultCulture not found into AppSettings.json"));
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

#endregion

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//Testar config
//var config = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<_2_SERVICES.Configurations.GeneralConfigs>>().Value;

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
