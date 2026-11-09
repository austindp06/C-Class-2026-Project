using BestiaryBlazor.Components;
using InteractiveBestiaryProject;

var builder = WebApplication.CreateBuilder(args);

// Turns on Blazor components with interactive (live) server rendering.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ---- Your bestiary, registered as services ----
// In the console app, Main() created these objects by hand with "new".
// Here we tell the app HOW to make them, and pages ask for them with @inject.
//
// Singleton = one shared copy for the whole app (the catalog never changes).
// Scoped    = one copy per user connection (each player gets their own journal
//             and current biome). A browser refresh starts a fresh session.
builder.Services.AddSingleton<List<Creature>>(_ => CreatureCatalog.Create());
builder.Services.AddSingleton<ICreatureSelector, WeightedCreatureSelector>();
builder.Services.AddScoped<ExplorationManager>();
builder.Services.AddScoped<JournalManager>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
