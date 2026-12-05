using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.API.DI_Config;
using SchoolManagementSystem.Infrastructure.Database;
using SchoolManagementSystem.Infrastructure.Middlewares;
using SchoolManagementSystem.Infrastructure.Seeder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    // This makes property name matching case-insensitive
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<SchoolAppDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("SchoolManagementSystemDB"));
});
// Register Custom Services.
builder.Services.CustomeServices(builder.Configuration);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

PermissionSeeder.SeedPermissions(app.Services);
await SuperAdminSeeder.SeedAsync(app.Services);
await RoleSeeder.SeedAsync(app.Services);
app.UseHttpsRedirection();
app.UseCors("CorsPolicy");
app.UseMiddleware<GlobalExceptionHandleMiddleware>();
app.UseSession();
app.UseAuthentication();
// app.UseMiddleware<SchoolContextMiddleware>();
app.UseAuthorization();
// app.UseMiddleware<PermissionMiddleware>();
app.MapControllers();
app.Run();
