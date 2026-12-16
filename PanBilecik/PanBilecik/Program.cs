using Microsoft.EntityFrameworkCore;
using PanBilecik.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddControllers();
builder.Services.AddDbContextFactory<PanBilecik.Features.Events.EventDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("Default")!));
builder.Services.AddSingleton<PanBilecik.Features.Events.EventStore>();

var app = builder.Build();

// Utworzenie bazy, zastosowanie migracji i seed przykładowych wydarzeń (tylko gdy tabela jest pusta).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PanBilecik.Features.Events.EventDbContext>();
    db.Database.Migrate();
    if (!db.Events.Any())
    {
        db.Events.AddRange(PanBilecik.Features.Events.EventSeed.Examples());
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(PanBilecik.Client._Imports).Assembly);

app.Run();

