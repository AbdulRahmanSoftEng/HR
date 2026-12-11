var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// =====================================================
// 6. CORS Configuration
// =====================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("HRSystemApiCorsPolicy", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7218",
                "http://localhost:5268"
                )
            .AllowAnyHeader()
            .AllowAnyMethod();

    });
});

var app = builder.Build();

// =====================================================
// 8. Configure HTTP Request Pipeline
// =====================================================

// Swagger
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS Redirection
app.UseHttpsRedirection();

// CORS
app.UseCors("HRSystemApiCorsPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
