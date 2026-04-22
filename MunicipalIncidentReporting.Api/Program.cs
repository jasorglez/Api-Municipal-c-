using Microsoft.EntityFrameworkCore;
using MunicipalIncidentReporting.Api.DbContext;
using MunicipalIncidentReporting.Api.Repositories;
using MunicipalIncidentReporting.Api.Services;

var builder = WebApplication.CreateBuilder(args);
const string AdminCorsPolicy = "AdminCorsPolicy";

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy(AdminCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddDbContext<MunicipalIncidentReportingDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICitizenReportRepository, CitizenReportRepository>();
builder.Services.AddScoped<IChatSessionRepository, ChatSessionRepository>();
builder.Services.AddScoped<ICitizenReportService, CitizenReportService>();
builder.Services.AddScoped<IWhatsAppWebhookService, WhatsAppWebhookService>();
builder.Services.AddScoped<ITwilioWhatsAppWebhookService, TwilioWhatsAppWebhookService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(AdminCorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
