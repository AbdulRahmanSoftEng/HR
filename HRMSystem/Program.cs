using HRMSystem.Authorization;
using HRSystemApi.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);


// =====================================================
// 0. Configuration
// =====================================================
string secretKey = builder.Configuration["JwtSettings:SecretKey"];

if (string.IsNullOrEmpty(secretKey))
{
    throw new InvalidOperationException(
        "JwtSettings:SecretKey is not configured. ");
}

// =====================================================
// 1. JWT Authentication Configuration
// =====================================================
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // TokenValidationParameters define how incoming JWTs will be validated.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Ensures the token was issued by a trusted issuer.
            ValidateIssuer = true,


            // Ensures the token is intended for this API (audience check).
            ValidateAudience = true,


            // Ensures the token has not expired.
            ValidateLifetime = true,


            // Ensures the token signature is valid and was signed by the API.
            ValidateIssuerSigningKey = true,


            // The expected issuer value (must match the issuer used when creating the JWT).
            ValidIssuer = "HRSystemApi",


            // The expected audience value (must match the audience used when creating the JWT).
            ValidAudience = "HRSystemApiUsers",


            // The secret key used to validate the JWT signature.
            // This must be the same key used when generating the token.
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),

            ClockSkew = TimeSpan.Zero
        };
    });


// =====================================================
// 2. Authorization Configuration
// =====================================================
builder.Services.AddSingleton<IAuthorizationHandler, EmployeeOwnerOrAdminHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, UserOwnerOrAdminHandler>();

// Register authorization services.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EmployeeOwnerOrAdmin", policy =>

        policy.Requirements.Add(new EmployeeOwnerOrAdminRequirement()));

    options.AddPolicy("UserOwnerOrAdmin", policy =>

        policy.Requirements.Add(new UserOwnerOrAdminRequirement()));
});

// =====================================================
// 3. Rate Limiting Configuration
// =====================================================
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("AuthLimiter", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ip,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});

// =====================================================
// 4. Controllers Configuration
// =====================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// =====================================================
// 5. Swagger / OpenAPI Configuration
// =====================================================
builder.Services.AddSwaggerGen(options =>
{
    // Define JWT Bearer security scheme
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        // The name of the HTTP header where the token will be sent.
        Name = "Authorization",


        // Indicates this is an HTTP authentication scheme.
        Type = SecuritySchemeType.Http,


        // Specifies the authentication scheme name.
        // Must be exactly "Bearer" for JWT Bearer tokens.
        Scheme = "Bearer",


        // Optional metadata to describe the token format.
        BearerFormat = "JWT",


        // Specifies that the token is sent in the request header.
        In = ParameterLocation.Header,


        // Text shown in Swagger UI to guide the user.
        Description = "Enter: Bearer {your JWT token}"
    });


    // Configure security requirement
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                // Reference the previously defined "Bearer" security scheme.
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },


            // No scopes are required for JWT Bearer authentication.
            // This array is empty because JWT does not use OAuth scopes here.
            new string[] {}
        }
    });
});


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

// Rate Limiting
app.UseRateLimiter();

// Authentication
app.UseAuthentication();

// Authorization
app.UseAuthorization();

// Map Controllers
app.MapControllers();


// =====================================================
// 9. Run Application
// =====================================================

app.Run();