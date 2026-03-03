using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Configuration;
using MDM.BVCR.Core;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Dto.Authorize.Permissions;
using MDM.BVCR.Dto.Authorize.PolicyTypes;
using MDM.BVCR.Dto.EmailService;
using MDM.BVCR.Services;
using MDM.BVCR.Services.Background.Jobs;
using MDM.BVCR.Services.ExportFile;
using MDM.BVCR.Services.Hubs;
using MDM.BVCR.StartupConfig;
using MDM.BVCR.StartupConfig.CustomMiddleware;
using MDM.BVCR.Utility;
using MDM.BVCR.Utility.Helper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.OData.Batch;
using Microsoft.AspNetCore.OData.NewtonsoftJson;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Serialization;
using OData.Swagger.Services;
using System.Text;
using static MDM.BVCR.StartupConfig.EdmModelOdata;

namespace MDM.BVCR;

internal class Program
{
    private static void Main(string[] args)
    {
        const string defaultCorsPolicyName = "localhost";

        var builder = WebApplication.CreateBuilder(args);
        var configuration = builder.Configuration;

        // Add services to the container.
        builder.Services.AddControllers();

        //Configure CORS 
        builder.Services.AddCors(options =>
        {
            options.AddPolicy(defaultCorsPolicyName, b =>
            {
                b.WithOrigins([.. configuration["App:CorsOrigins"].Split(",", StringSplitOptions.RemoveEmptyEntries)])
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        builder.Services.AddDbContext<MDMDbContext>(
            options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
        );

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();
        builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
            })
            .AddRoles<AspNetRole>()
            .AddEntityFrameworkStores<MDMDbContext>();

        //Policy Authorize
        builder.Services.AddAuthorization(config =>
        {
            //config.AddPolicy(PolicyTypes.HanMuc.VIEW, policy => { policy.RequireClaim(CustomClaimTypes.Permission, Permissions.HanMuc.VIEW); });
            List<string> listNameOfModules = ["Department", "Staff", "Position", "Menu"];
            List<string> listPermissions = [];
            foreach (var module in listNameOfModules)
            {
                var permissionsOfModule = Permissions.GeneratePermissionsForModule(module);
                listPermissions.AddRange(permissionsOfModule);
            }
            foreach (var permission in listPermissions)
            {
                config.AddPolicy(PolicyTypes.GeneratePolicyType(permission), policy => { policy.RequireClaim(CustomClaimTypes.Permission, permission); });
            }
        });

        //Email
        var emailConfig = configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>();
        builder.Services.AddSingleton(emailConfig);
        builder.Services.AddTransient<IEmailSender, EmailSender>();

        builder.Services.AddDependencyInjectionSetUp();

        builder.Services
            .AddControllers(options =>
            {
                // Th�m filter x? l� $search t? ??ng cho t?t c? entity
                options.Filters.Add<GlobalODataSearchFilter>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null; // Gi? nguy�n t�n thu?c t�nh
            })
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = null // Gi? nguy�n t�n thu?c t�nh
                };
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            })
            .AddODataNewtonsoftJson()
            .AddOData(options =>
            {
                var defaultBatchHandler = new DefaultODataBatchHandler
                {
                    MessageQuotas =
                    {
                        MaxNestingDepth = 2,
                        MaxOperationsPerChangeset = 10,
                        MaxReceivedMessageSize = 100
                    }
                };

                var model = EdmModelOdata.GetEdmModel();

                options.Select().Filter().OrderBy().Count().Expand().SetMaxTop(null);
                options.AddRouteComponents("odata", model, defaultBatchHandler);
            });
        builder.Services.AddHttpClient();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "MDM-BVCR API", Version = "v1" });

            c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = @"JWT Authorization header using the Bearer scheme. Example: 'Bearer 12345abcdef'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement(){
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header
                    },
                    new List<string>()
                }
            });

            c.DocInclusionPredicate((_, apiDesc) => apiDesc.RelativePath != null && !apiDesc.RelativePath.Contains('$'));

            c.CustomSchemaIds(type => type.FullName);
            c.OperationFilter<ODataOperationFilter>();
        });

        builder.Services.AddOdataSwaggerSupport();
        builder.Services.AddMvcCore(options =>
        {
            foreach (var outputFormatter in options.OutputFormatters.OfType<OutputFormatter>().Where(x => x.SupportedMediaTypes.Count == 0))
            {
                outputFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/prs.odatatestxx-odata"));
            }

            foreach (var inputFormatter in options.InputFormatters.OfType<InputFormatter>().Where(x => x.SupportedMediaTypes.Count == 0))
            {
                inputFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/prs.odatatestxx-odata"));
            }
        });

        builder.Services.AddLogging();

        builder.Services.Configure<JwtConfig>(configuration.GetSection("JwtConfig"));

        // Within this section we are configuring the authentication and setting the default scheme
        builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(jwt =>
            {
                var key = Encoding.ASCII.GetBytes(configuration["JwtConfig:Secret"]);
                jwt.SaveToken = true;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true, // this will validate the 3rd part of the jwt token using the secret that we added in the appsettings and verify we have generated the jwt token
                    IssuerSigningKey = new SymmetricSecurityKey(key), // Add the secret key to our Jwt encryption
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    RequireExpirationTime = false,
                    ValidateLifetime = true
                };
            });

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddApplicationInsightsTelemetry();
        builder.Services.AddAutoMapper(typeof(MDMMapperProfile).Assembly);

        // Config Quartz
        builder.Services.Configure<JobSettings>(configuration.GetSection("JobSetting"));
        builder.Services.RegisterBackgroundServices(configuration.GetSection("JobSetting").Get<JobSettings>() ?? new JobSettings());

        // Config Queue background tasks
        builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
        builder.Services.AddHostedService<QueuedProcessorBackgroundService>();

        builder.Services.AddTransient<IUserResolveService, UserResolveService>();
        builder.Services.AddSignalR();

        // Collect LibreOffice path for prioritize:
        // 1. ENV: LIBREOFFICE_PATH
        // 2. appsettings.*.json (VD: appsettings.Production.json)
        // 3. Default hardcode
        var libreOfficePath = Environment.GetEnvironmentVariable("LIBREOFFICE_PATH")
                              ?? builder.Configuration["LibreOffice:Path"]
                              ?? @"C:\Program Files\LibreOffice\program\soffice.exe";

        Console.WriteLine($"[Startup] LibreOffice Path = {libreOfficePath}");

        builder.Services.AddSingleton(new LibreOfficeOptions { Path = libreOfficePath });
        builder.Services.AddSingleton<IFileConvertService, LibreOfficeConvertService>();

        //Task.Run(() =>
        //{
        //    Console.WriteLine("[Startup] Warming up LibreOffice...");
        //    LibreOfficeHelper.WarmUpLibreOffice(libreOfficePath);
        //});

        var app = builder.Build();

        // Warm-up LibreOffice khi app start
        // LibreOfficeHelper.WarmUpLibreOffice(libreOfficePath);
        Task.Run(() => LibreOfficeHelper.WarmUpLibreOffice(libreOfficePath));


        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseMigrationsEndPoint();
            app.UseSwagger();
            app.UseSwaggerUI((config) =>
            {
                config.SwaggerEndpoint("/swagger/v1/swagger.json", "MDM-BVCR Api");
                config.DocumentTitle = "API MDM";
            });
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }
        app.UseCors(defaultCorsPolicyName); //Enable CORS!

        app.UseODataBatching();
        app.UseMiddleware<ODataBatchHttpContextMiddleware>();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseResponseCaching();
        app.MapHub<NotificationHub>("/Notification");
        app.MapHub<DataUpdateHub>("/DataUpdate");
        app.MapControllers();
        app.Run();
    }
}