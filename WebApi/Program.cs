using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repository;
using Services;
using WebApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
#region Add services
builder.Services.AddControllers();
builder.Services.AddTransient<IUsersServices, UsersServices>();
builder.Services.AddTransient<IUsersRepository, UsersRepository>();
builder.Services.AddTransient<IProductsRepository, ProductsRepository>();
builder.Services.AddTransient<IProductsServices, ProductsServices>();
builder.Services.AddTransient<IPasswordValidity, PasswordStrength>();
builder.Services.AddTransient<IOrdersServices, OrdersServices>();
builder.Services.AddTransient<IOrdersRepository, OrdersRepository>();
builder.Services.AddTransient<ICategoriesServices,CategoriesServices>();
builder.Services.AddTransient<ICategoriesRepository,CategoriesRepository>();
builder.Services.AddTransient<IRatingBL, RatingBL>();
builder.Services.AddTransient<IRatingDL, RatingDL>();

builder.Services.AddAutoMapper(config => config.AddProfile<AutoMapping>());
#endregion


builder.Host.UseNLog();
builder.Services.AddOpenApi();


builder.Services.AddDbContext<MyShopContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString
        ("DefaultConnection")), ServiceLifetime.Transient);

var app = builder.Build();


// Configure the HTTP request pipeline.
// Home and School are development machines too, each with its own appsettings file.
if (app.Environment.IsDevelopment()
    || app.Environment.IsEnvironment("Home")
    || app.Environment.IsEnvironment("School"))
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

// First in the pipeline, so it catches exceptions from everything after it.
app.UseErrorHandlingMiddleware();

app.UseHttpsRedirection();

app.UseStaticFiles();

// Only API requests are recorded in the RATING table. MapWhen opens a separate branch that does not
// return to the main pipeline, so the branch needs its own routing and endpoints.
app.MapWhen(
    context => context.Request.Path.StartsWithSegments("/api"),
    apiBranch =>
    {
        apiBranch.UseRouting();
        apiBranch.UseAuthorization();
        apiBranch.UseRatingMiddleware();
        apiBranch.UseEndpoints(endpoints => endpoints.MapControllers());
    });

// Runs once, when the application has started and is ready for requests.
app.Lifetime.ApplicationStarted.Register(() =>
    app.Logger.LogInformation("Application works: {StartTime}", DateTime.Now));

app.Run();


