var builder = WebApplication.CreateBuilder(args);

// Aquí se registrarán los servicios (DI) cuando existan Application e Infrastructure.

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

// Sirve los archivos del framework Blazor WASM (_framework/*) y los estáticos de GestorTareas.Client.
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

// Aquí se mapearán los endpoints de la API (Minimal APIs) bajo /api.

// Cualquier ruta que no sea archivo ni endpoint cae en la SPA de Blazor.
app.MapFallbackToFile("index.html");

app.Run();
