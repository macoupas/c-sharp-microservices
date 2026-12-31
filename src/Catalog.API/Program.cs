using Catalog.API;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddApplicationServices();
builder.Services.AddProblemDetails();

builder.Services.AddApiVersioning(options =>
{
    options.ReportApiVersions = true;
})
    .AddApiExplorer(options => options.GroupNameFormat = "'v'VVV");

// Le nom du document doit correspondre au groupe de version (v1)
builder.Services.AddOpenApi("v1");

var app = builder.Build();

app.UseExceptionHandler();

app.MapDefaultEndpoints();

app.UseStatusCodePages();

app.MapCatalogApi();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Catalog API v1"));
}

app.UseHttpsRedirection();

app.Run();