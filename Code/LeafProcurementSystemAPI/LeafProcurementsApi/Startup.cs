using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using LeafProcurementsApi.Configurations.JwtAuth;
using LeafProcurementsApi.Helpers;
using LPS_Context;
using LPS_DataModels.Users;
using LPS_Services.Users.Services;
using LPS_Services.Users.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using LPS_Services.Setup;
using LPS_DataModels.Procurement;
using LPS_Services.Administration;
using LPS_Services.Procurement;
using LPS_Services.AuditManagement;
using DevExpress.AspNetCore;
using System.IO;
using Microsoft.Extensions.FileProviders;

namespace LeafProcurementsApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<LeafDbContext>(options =>
               options.UseSqlServer(
                   Configuration.GetConnectionString("DefaultConnection")));
            SQLHelper.connectionString = Configuration.GetConnectionString("DefaultConnection");
            SQLHelper.conStrLiveServer = Configuration.GetConnectionString("SecondConnectionString");
            services.AddIdentity<ApplicationUser, ApplicationRole>(
                 option =>
                 {
                     option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(2546280);
                     option.Lockout.MaxFailedAccessAttempts = 5;
                     option.Lockout.AllowedForNewUsers = false;
                 }).AddEntityFrameworkStores<LeafDbContext>().AddDefaultTokenProviders();
            var jwtTokenConfig = Configuration.GetSection("jwtTokenConfig").Get<JwtTokenConfig>();
            services.AddSingleton(jwtTokenConfig);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = true;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtTokenConfig.Issuer,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtTokenConfig.Secret)),
                    ValidAudience = jwtTokenConfig.Audience,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
                x.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            });
            services.AddDevExpressControls();
            services.AddControllers();
            services.AddCors();
            services.AddSingleton<IJwtAuthManager, JwtAuthManager>();
            services.AddHostedService<JwtRefreshTokenCache>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();

            #region Setup
            services.AddTransient<BankService>();
            services.AddTransient<BranchService>();
            services.AddTransient<AccountService>();
            services.AddTransient<GradeService>();
            services.AddTransient<SubGradeService>();
            services.AddTransient<GrowerService>();
            services.AddTransient<CompanyService>();
            services.AddTransient<CompanySignatoryService>();
            services.AddTransient<LocationService>();
            services.AddTransient<ShedService>();
            services.AddTransient<QuotaService>();
            services.AddTransient<LotService>();
            services.AddTransient<WareHouseService>();
            services.AddTransient<GLTService>();
            services.AddTransient<ReClassificationGradeService>();
            services.AddTransient<BaleRegistrationService>();
            services.AddTransient<CashierService>();
            services.AddTransient<GLTGradeService>();
            services.AddTransient<GLTSubGradeService>();
            services.AddTransient<DriverService>();
            #endregion
            #region Administration
            services.AddTransient<TransportService>();
            #endregion
            #region Warehouse
            services.AddTransient<GTNService>();
            services.AddTransient<GRNService>();
            #endregion
            #region auditmanagement
            services.AddTransient<GoodsReceiveAuditService>();
            #endregion
            services.AddScoped<LogUserActivity>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            var reportDirectory = Path.Combine(env.ContentRootPath, "Reports");
            DevExpress.XtraReports.Web.Extensions.ReportStorageWebExtension.RegisterExtensionGlobal(new ReportStorageWebExtension(env));
            DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode = DevExpress.XtraReports.UI.DataBindingMode.Expressions;
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler(builder =>
                {
                    builder.Run(async context =>
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        var error = context.Features.Get<IExceptionHandlerFeature>();
                        if (error != null)
                        {
                            context.Response.AddApplicationError(error.Error.Message);
                            await context.Response.WriteAsync(error.Error.Message);
                        }
                    });
                });
            }
            app.UseCors(c => c.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            app.UseDevExpressControls();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseStaticFiles();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
