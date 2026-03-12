using HotelBooking.WebUI.Server.Components;
using HotelBooking.Infrastructure;
using HotelBooking.Application;

var builder = WebApplication.CreateBuilder(args);

// ── Blazor ──────────────────────────────────────────────────────────────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();  // ← this was missing!

// ── Application (MediatR) ───────────────────────────────────────────────────
builder.Services.AddApplication();

// ── Infrastructure (DbContext, Repositories) ────────────────────────────────
builder.Services.AddInfrastructure(builder.Configuration);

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
    .AddInteractiveServerRenderMode();  // ← and this!

app.Run();