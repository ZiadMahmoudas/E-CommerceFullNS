using API.Database;
// using API.Interfaces;
using API.Repo;
using API.Repo.interfaceRepo;
// using API.Repositories;
using API.services;
using API.services.interfaceService;
using API.Services;
using API.Services.Implementation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Stripe;
using Stripe.V2;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
     options.SwaggerDoc("v1", new() { Title = "Auth API", Version = "v1" });
     options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
     {
          Name = "Authorization",
          Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
          Scheme = "Bearer",
          BearerFormat = "JWT",
          In = Microsoft.OpenApi.Models.ParameterLocation.Header,
          Description = "Enter your JWT token in this format: Bearer {your token}"
     });

     options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("sqlserver"),
    sqlOptions => sqlOptions.EnableRetryOnFailure())
);
builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();

// Register Repositories
builder.Services.AddScoped<IAuthRepo, AuthRepo>();
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddScoped<IWishlistRepo, WishlistRepo>();
builder.Services.AddScoped<ICartRepo, CartRepo>();
builder.Services.AddScoped<ICouponRepo, CouponRepo>();
// Program.cs
builder.Services.AddScoped<IOrderRepo, OrderRepo>();
builder.Services.AddScoped<IOrderService, API.services.OrderService>();
builder.Services.AddScoped<IOrderItemRepo, OrderItemRepo>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();
// Register Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailOTPService, GmailEmailService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
builder.Services.AddScoped<IProductService, API.Services.Implementation.ProductService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IEmailServiceCoupons, EmailServiceCoupons>();
builder.Services.AddHttpClient("WhatsAppClient", client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "WhatsApp-Bot/1.0");
});
builder.Services.AddScoped<WhatsAppService>();

builder.Services.AddScoped<GeminiService>();

builder.Services.AddScoped<IPaymentRepo, PaymentRepo>();
builder.Services.AddScoped<IPaymentService, API.Services.Implementation.PaymentService>();

StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];
builder.Services.AddScoped<ICouponService,API.Services.Implementation.CouponService>();
builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
     options.AddPolicy("AllowFrontend", builder =>
     {
          builder.WithOrigins("http://localhost:4200", "https://localhost:4200")
                .AllowCredentials()
                .AllowAnyHeader()
                .AllowAnyMethod();
     });
});

builder.Services.AddAuthentication(options =>
{
     options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);
    
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ClockSkew = TimeSpan.Zero,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        NameClaimType = ClaimTypes.NameIdentifier,
        RoleClaimType = ClaimTypes.Role
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // 1️⃣ Try to read from Cookie first (for API requests)
            var accessToken = context.Request.Cookies["accessToken"];
            
            // 2️⃣ If not in cookie, check query string (SignalR)
            if (string.IsNullOrEmpty(accessToken))
            {
                var path = context.HttpContext.Request.Path;
                
                if (path.StartsWithSegments("/presenceHub") || 
                    path.StartsWithSegments("/gameHub"))
                {
                    accessToken = context.Request.Query["access_token"];
                }
            }
            
            // 3️⃣ If not in cookie or query, check Authorization header
            if (string.IsNullOrEmpty(accessToken))
            {
                accessToken = context.Request.Headers["Authorization"]
                    .FirstOrDefault()?.Replace("Bearer ", "");
            }
            
            if (!string.IsNullOrEmpty(accessToken))
            {
                context.Token = accessToken;
            }
            
            return Task.CompletedTask;
        }
    };
});


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
     app.UseDeveloperExceptionPage();
}
else
{
     app.UseExceptionHandler("/error");
}

app.Map("/error", (HttpContext http) =>
{
     var feature = http.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
     return Results.Problem(feature?.Error?.ToString());
});

app.UseStaticFiles();
seedAdmin.Seed(app);
app.UseRouting();
app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();