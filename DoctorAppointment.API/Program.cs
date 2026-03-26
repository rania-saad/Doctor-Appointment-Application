using DoctorAppointment.API.Hubs;
using DoctorAppointment.API.Middlewares;
using DoctorAppointment.API.signalR;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Application.Interfaces;
using DoctorAppointment.Application.Services;
using DoctorAppointment.Application.Settings;
using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using DoctorAppointment.Infrastructure;
using DoctorAppointment.Infrastructure.Data;
using DoctorAppointment.Infrastructure.Jobs;
using DoctorAppointment.Infrastructure.Repository;
using DoctorAppointment.Infrastructure.Seeders;
using DoctorAppointment.Infrastructure.Services;
using HMS_ASP_REACT.Server.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;



// ==================== SERILOG CONFIGURATION (Early Initialization) ==================== //
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithEnvironmentName()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}",
        theme: AnsiConsoleTheme.Code)
    .WriteTo.File(
        path: "logs/doctor-appointment-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        fileSizeLimitBytes: 10_485_760, // 10MB
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/doctor-appointment-errors-.log",
        rollingInterval: RollingInterval.Day,
        restrictedToMinimumLevel: LogEventLevel.Error,
        retainedFileCountLimit: 90,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    Log.Information("🚀 Starting Doctor Appointment Application");

    var builder = WebApplication.CreateBuilder(args);

    // ==================== SERILOG INTEGRATION ==================== //
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithEnvironmentName()
        .WriteTo.Console(
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}",
            theme: AnsiConsoleTheme.Code)
        .WriteTo.File(
            path: "logs/doctor-appointment-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            fileSizeLimitBytes: 10_485_760,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
        .WriteTo.File(
            path: "logs/doctor-appointment-errors-.log",
            rollingInterval: RollingInterval.Day,
            restrictedToMinimumLevel: LogEventLevel.Error,
            retainedFileCountLimit: 90,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"));

    builder.Services.Configure<TwilioSettings>(
    builder.Configuration.GetSection("Twilio"));

    // Register Serilog as singleton for injection
    builder.Services.AddSingleton(Log.Logger);

    // ==================== CONFIGURATION VALIDATION ==================== //
    var jwtKey = builder.Configuration["Jwt:Key"];
    var jwtIssuer = builder.Configuration["Jwt:Issuer"];
    var jwtAudience = builder.Configuration["Jwt:Audience"];
    var googleClientId = builder.Configuration["Google:ClientId"];
    var googleClientSecret = builder.Configuration["Google:ClientSecret"];

    if (string.IsNullOrEmpty(jwtKey))
        throw new InvalidOperationException("JWT Key not configured in appsettings.json");
    if (string.IsNullOrEmpty(jwtIssuer))
        throw new InvalidOperationException("JWT Issuer not configured in appsettings.json");
    if (string.IsNullOrEmpty(jwtAudience))
        throw new InvalidOperationException("JWT Audience not configured in appsettings.json");
    if (string.IsNullOrEmpty(googleClientId))
        Log.Warning("⚠️ Google ClientId not configured - Google authentication will not work");
    if (string.IsNullOrEmpty(googleClientSecret))
        Log.Warning("⚠️ Google ClientSecret not configured - Google authentication will not work");

    Log.Information("✅ Configuration validated successfully");

    // ==================== DATABASE CONFIGURATION ==================== //
    builder.Services.AddDbContext<HealthcareDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("Rania"),
            sqlOptions =>
            {
                sqlOptions.MigrationsAssembly("DoctorAppointment.Infrastructure");
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(30);
            })
        .EnableSensitiveDataLogging(builder.Environment.IsDevelopment())
        .EnableDetailedErrors(builder.Environment.IsDevelopment()));

    Log.Information("✅ Database context configured");

    builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    });

    // ==================== REPOSITORIES ==================== //
    builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
    builder.Services.AddScoped<IBookingRepositoy, BookingRepository>();

    Log.Information("✅ Repositories registered");

    // ==================== APPLICATION SERVICES ==================== //
    builder.Services.AddScoped<IAccountService, AccountService>();
    builder.Services.AddScoped<IBookingService, BookingService>();

    builder.Services.AddScoped<IOtpService, OtpService>();
    builder.Services.AddScoped<ISmsService, TwilioSmsService>();




    builder.Services.AddScoped<IMessageService, MessageService>();

    builder.Services.AddScoped<IConversationRepository, ConversationRepository>();

    builder.Services.AddScoped<IMessageRepository, MessageRepository>();
    builder.Services.AddScoped<IConversationService, ConversationService>();


    // Add SignalR services
    builder.Services.AddSignalR(options =>
    {
        options.EnableDetailedErrors = true; // Only for development
        options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
    });



    builder.Services.AddScoped<ISignalRService>(provider =>
    {
        var hubContext = provider.GetRequiredService<IHubContext<ChatHub>>();
        return new SignalRService(hubContext);
    });


    // ==================== JOBS ==================== //
    builder.Services.AddHostedService<OtpCleanupService>();


    Log.Information("✅ Application services registered");

    // ==================== MEMORY CACHE WITH SIZE LIMITS ==================== //
    builder.Services.AddMemoryCache(options =>
    {
        options.SizeLimit = 1024; // Limit total cache size
        options.CompactionPercentage = 0.25; // Remove 25% when size limit reached
        options.ExpirationScanFrequency = TimeSpan.FromMinutes(5); // Scan for expired items
    });

    Log.Information("✅ Memory cache configured with size limits");

    // ==================== RESPONSE COMPRESSION ==================== //
    builder.Services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
        options.Providers.Add<BrotliCompressionProvider>();
        options.Providers.Add<GzipCompressionProvider>();
    });

    builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
    {
        options.Level = CompressionLevel.Fastest;
    });

    builder.Services.Configure<GzipCompressionProviderOptions>(options =>
    {
        options.Level = CompressionLevel.Fastest;
    });

    Log.Information("✅ Response compression configured");

    // ==================== CORS CONFIGURATION ==================== //
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("ReactApp", policy =>
        {
            policy.WithOrigins(
                    "https://localhost:52442",
                    "http://localhost:52442",
                    "https://yourdomain.com") // Add production domain
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials()
                  .SetIsOriginAllowedToAllowWildcardSubdomains();
        });
    });

    Log.Information("✅ CORS configured");

    // ==================== IDENTITY CONFIGURATION ==================== //
    builder.Services.Configure<IdentityOptions>(options =>
    {
        // Password settings - PRODUCTION STRENGTH
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;
        options.Password.RequiredUniqueChars = 4;

        // Lockout settings - ENHANCED SECURITY
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;

        // User settings
        options.User.RequireUniqueEmail = true;
        options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

        // Sign-in settings
        options.SignIn.RequireConfirmedEmail = false; // Set to true in production
        options.SignIn.RequireConfirmedPhoneNumber = false;
    });

    builder.Services.AddIdentity<User, IdentityRole<string>>(options =>
            options.SignIn.RequireConfirmedAccount = false) // Set to true in production
        .AddRoles<IdentityRole<string>>()
        .AddEntityFrameworkStores<HealthcareDbContext>()
        .AddDefaultTokenProviders()
        .AddSignInManager<SignInManager<User>>();

    Log.Information("✅ Identity configured");

    // ==================== JWT AUTHENTICATION ==================== //
    var authenticationBuilder = builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero, // No clock skew for security
            RequireExpirationTime = true
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Support cookie-based auth as fallback
                if (string.IsNullOrEmpty(context.Request.Headers["Authorization"]))
                {
                    context.Token = context.Request.Cookies["token"];
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                {
                    context.Response.Headers.Append("Token-Expired", "true");
                    Log.Warning("JWT token expired for request: {Path}", context.Request.Path);
                }
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Log.Debug("JWT token validated for user: {User}", context.Principal?.Identity?.Name);
                return Task.CompletedTask;
            }
        };
    });

    // Only add Google authentication if credentials are configured
    if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret))
    {
        authenticationBuilder.AddGoogle(options =>
        {
            options.ClientId = googleClientId;
            options.ClientSecret = googleClientSecret;
            options.CallbackPath = "/signin-google";
            options.SaveTokens = true;
        });
        Log.Information("✅ Authentication configured (JWT + Google)");
    }
    else
    {
        Log.Information("✅ Authentication configured (JWT only)");
    }

    // ==================== COOKIE AUTHENTICATION ==================== //
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/api/account/login";
        options.AccessDeniedPath = "/api/account/accessdenied";
        options.LogoutPath = "/api/account/logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;

        options.Cookie.Name = "DoctorAppointment.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
        options.Cookie.SameSite = SameSiteMode.Strict; // CSRF protection
        options.Cookie.IsEssential = true;
        options.Cookie.MaxAge = TimeSpan.FromHours(1);

        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

    // ==================== AUTHORIZATION POLICIES ==================== //
    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
        options.AddPolicy("DoctorOnly", policy => policy.RequireRole("Doctor"));
        options.AddPolicy("PatientOnly", policy => policy.RequireRole("Patient"));
        options.AddPolicy("AdminOrDoctor", policy => policy.RequireRole("Doctor", "Admin"));
        options.AddPolicy("AdminOrHelper", policy => policy.RequireRole("Admin", "Helper"));
        options.AddPolicy("All", policy => policy.RequireRole("Patient", "Admin", "Doctor", "Helper"));
    });

    Log.Information("✅ Authorization policies configured");

    // ==================== JSON SERIALIZATION ==================== //
    builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = false;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

    // ==================== REQUEST SIZE LIMITS ==================== //
    builder.Services.Configure<FormOptions>(options =>
    {
        options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10MB
        options.ValueLengthLimit = 10 * 1024 * 1024;
        options.BufferBodyLengthLimit = 10 * 1024 * 1024;
    });

    builder.Services.Configure<IISServerOptions>(options =>
    {
        options.MaxRequestBodySize = 10 * 1024 * 1024; // 10MB
    });

    // ==================== HSTS CONFIGURATION ==================== //
    builder.Services.AddHsts(options =>
    {
        options.MaxAge = TimeSpan.FromDays(365);
        options.IncludeSubDomains = true;
        options.Preload = true;
    });

    // ==================== RESPONSE CACHING ==================== //
    builder.Services.AddResponseCaching();

    // ==================== SWAGGER/OPENAPI ==================== //
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Doctor Appointment API",
            Version = "v1",
            Description = "Production-ready Doctor Appointment Management System",
            Contact = new OpenApiContact
            {
                Name = "API Support",
                Email = "support@doctorappointment.com"
            }
        });

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    Log.Information("✅ Swagger configured");

    var app = builder.Build();

    // ==================== DATABASE SEEDING (.NET 9.0 Style) ==================== //
    try
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        Log.Information("🌱 Starting database seeding...");
        await DatabaseSeeder.SeedAllDataAsync(services);
        Log.Information("✅ Database seeding completed successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "💥 An error occurred while seeding the database");
        // Don't throw - allow app to continue running even if seeding fails
    }

    // ==================== MIDDLEWARE PIPELINE ==================== //

    // Add Serilog request logging
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";
        options.GetLevel = (httpContext, elapsed, ex) => elapsed > 1000
            ? LogEventLevel.Warning
            : LogEventLevel.Information;
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].ToString());
        };
    });

    // Global Exception Handler (Must be first)
    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Doctor Appointment API V1");
            c.RoutePrefix = "swagger";
            c.DisplayRequestDuration();
        });
        Log.Information("✅ Development environment - Swagger UI enabled");
    }
    else
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
        Log.Information("✅ Production environment - HSTS enabled");
    }

    // Security Headers
    app.UseMiddleware<SecurityHeaderMiddleware>();

    // Response Compression
    app.UseResponseCompression();

    // HTTPS Redirection
    app.UseHttpsRedirection();

    // Routing
    app.UseRouting();

    // CORS
    app.UseCors("ReactApp");

    // Static Files with caching
    app.UseDefaultFiles();
    app.UseStaticFiles(new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            // Cache static files for 7 days
            ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=604800");
            ctx.Context.Response.Headers.Append("Expires", DateTime.UtcNow.AddDays(7).ToString("R"));
        }
    });

    app.MapHub<ChatHub>("/chathub");

    // Response Caching
    app.UseResponseCaching();

    // Rate Limiting
    app.UseMiddleware<RateLimitingMiddleware>();

    // Authentication
    app.UseAuthentication();

    // Authorization
    app.UseAuthorization();

    // Role Authorization
    app.UseMiddleware<RoleAuthorizationMiddleware>();

    // Permission Authorization
    app.UseMiddleware<PermissionAuthorizationMiddleware>();

    // Performance Logging
    app.UseMiddleware<PerformanceLoggingMiddleware>();

    // Map Controllers
    app.MapControllers();

    Log.Information("✅ Middleware pipeline configured");
    Log.Information("🚀 Application started successfully");
    Log.Information("🌐 Running in {Environment} environment", app.Environment.EnvironmentName);

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "💥 Application failed to start");
}
finally
{
    Log.Information("🛑 Application shutting down");
    Log.CloseAndFlush();
}