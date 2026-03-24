
using TravelMS.Infrastructure.CoreService.BackgroundJobs;
using TravelMS.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerWithAuth();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddHostedService<SubscriptionRenewalJob>();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"];
    options.InstanceName = builder.Configuration["Redis:InstanceName"];
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = new TravelMS.Infrastructure.CoreService.Data.DbSeeder(
        scope.ServiceProvider.GetRequiredService<IConfiguration>());
    await seeder.SeedAsync();
}
app.UseSwaggerIfDev();


app.UseHttpsRedirection();
app.UseCors("ServiceCors");     // 3. CORS  (must be before auth)
app.UseRouting();
app.UseCustomMiddlewares();
app.MapControllers();







app.Run();