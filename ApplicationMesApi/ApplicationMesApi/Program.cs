using System.Text.Json.Serialization;
using ApplicationMesApi.Data;
using ApplicationMesApi.Middleware;
using ApplicationMesApi.Repositories;
using ApplicationMesApi.Security;
using ApplicationMesApi.Serialization;
using ApplicationMesApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new WipStatusJsonConverter());
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

var connectionString = ConnectionStringProtector.Resolve(builder.Configuration);

builder.Services.AddDbContext<MesDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IStoredProcedureExecutor, StoredProcedureExecutor>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IRawMaterialService, RawMaterialService>();
builder.Services.AddScoped<IWipService, WipService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", policy =>
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<UserHeaderMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<MesDbContext>();
    await dbContext.Database.MigrateAsync();
    // Uncomment this line to get dummy examples.
    // await DbSeeder.SeedAsync(dbContext); 
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("AngularDev");
app.UseAuthorization();
app.MapControllers();

app.Run();
