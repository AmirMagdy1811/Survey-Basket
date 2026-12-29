using Hangfire;
using HangfireBasicAuthenticationFilter;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Serilog;
using SurveyBasket;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDependencies(builder.Configuration);



builder.Host.UseSerilog((context, configuration) =>

    configuration.ReadFrom.Configuration(context.Configuration)
    );

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/V1.json", "V1"));
    app.MapScalarApiReference();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseHangfireDashboard("/jobs", new DashboardOptions
{
    Authorization =
    [
          new HangfireCustomBasicAuthenticationFilter
           {
              User=app.Configuration.GetValue<string>("HangfireSettings:UserName"),
              Pass=app.Configuration.GetValue<string>("HangfireSettings:Password")
       }
    ],
    DashboardTitle = "Survey Basket DashBoard"
    //, IsReadOnlyFunc=(DashboardContext context) => true

});

var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
using var scope = scopeFactory.CreateScope();
var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
RecurringJob.AddOrUpdate("SendnewPollNotification", () => notificationService.SendNewPollNotification(null), Cron.Daily);
app.UseCors();
app.UseAuthorization();

app.MapControllers();
app.UseExceptionHandler();
app.UseRateLimiter();
app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapHealthChecks("health-check-api", new HealthCheckOptions
{
    Predicate = x => x.Tags.Contains("api"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.Run();
