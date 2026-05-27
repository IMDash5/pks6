var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("client", policy =>
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .SetIsOriginAllowed(_ => true) // dev-friendly (localhost ports vary)
            .AllowCredentials());
});

builder.Services.AddSqlite<BlazorServer.Data.AppDbContext>(
    builder.Configuration.GetConnectionString("Default") ?? "Data Source=app.db");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("client");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BlazorServer.Data.AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.Run();
