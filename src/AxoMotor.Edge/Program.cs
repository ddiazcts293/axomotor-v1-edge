using System.Text.Json;
using System.Text.Json.Serialization;
using AxoMotor.Edge.Components;
using AxoMotor.Edge.Configurations;
using AxoMotor.Edge.Data;
using AxoMotor.Edge.Messaging;
using AxoMotor.Edge.Services;
using AxoMotor.Edge.Types;
using MySql.EntityFrameworkCore.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "AxoMotor Edge API",
        Version = "1.0",
    });
});

// Pass settings objects

builder.Services.Configure<AxoMotorSettings>(
    builder.Configuration.GetSection("AxoMotor")
);
builder.Services.Configure<JsonSerializerOptions>(c =>
{
    c.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    c.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper));
});

// Add controllers to the container
builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<MessageQueue>();
builder.Services.AddSingleton<AxoMotorState>();
builder.Services.AddSingleton<MqttClientProvider>();
builder.Services.AddScoped<TripService>();
builder.Services.AddScoped<PositionService>();
builder.Services.AddScoped<DeviceService>();
builder.Services.AddHostedService<InternalMqttService>();
builder.Services.AddHostedService<GlobalMqttService>();
builder.Services.AddHostedService<GeolocationService>();

// Add database context
builder.Services.AddMySQLServer<AxoMotorContext>(
    builder.Configuration.GetConnectionString("MySQL")!
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AxoMotor Edge v1");
    });
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapControllers();
app.Run();
