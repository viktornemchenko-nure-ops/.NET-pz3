using PlantToxicityApp.Services;
using PlantToxicityApp.Models;
using Microsoft.Extensions.ML;
using System.IO;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddPredictionEnginePool<PlantData, PlantMulticlassPrediction>()
    .FromFile(modelName: "DogModel", filePath: Path.Combine(builder.Environment.ContentRootPath, "Models", "Trained", "DogModel.zip"), watchForChanges: true)
    .FromFile(modelName: "CatModel", filePath: Path.Combine(builder.Environment.ContentRootPath, "Models", "Trained", "CatModel.zip"), watchForChanges: true)
    .FromFile(modelName: "HorseModel", filePath: Path.Combine(builder.Environment.ContentRootPath, "Models", "Trained", "HorseModel.zip"), watchForChanges: true);

builder.Services.AddSingleton<PlantToxicityService>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<PlantToxicityService>();
    service.TrainModels();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
