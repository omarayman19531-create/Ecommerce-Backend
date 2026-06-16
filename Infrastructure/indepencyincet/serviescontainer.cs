using ecomerce.domain.entity;
using ecomerce.domain.entity.identity;
using ecomerce.domain.interfac;
using ecomerce.domain.interfac.Authentaication;
using ecomerce.domain.interfac.cart;
using ecomerce.infrsutractor.Data;
using ecomerce.infrsutractor.implmenapplogger;
using ecomerce.infrsutractor.Middleware;
using ecomerce.infrsutractor.repostry;
using ecomerce.infrsutractor.repostry.Authentaction;
using ecomerce.infrsutractor.repostry.cart;
using ecomerce.infrsutractor.servies;
using ecommerce.application.servies.interfacee.cart;
using ecommerce.application.servies.interfacee.Logging;
using EntityFramework.Exceptions.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Stripe;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ecomerce.infrsutractor.indepencyincet
{
    public static class serviescontainer
    {
        public static IServiceCollection Addinfrustracuteservice(this IServiceCollection services,IConfiguration config)
        {
            StripeConfiguration.ApiKey =
        config["Stripe:SecretKey"];

            services.AddRateLimiter(opation =>
            {
                opation.AddSlidingWindowLimiter(policyName: "retelimte1", fixedoptaion =>
                {
                    fixedoptaion.PermitLimit = 8;
                    fixedoptaion.QueueLimit = 0;
                    fixedoptaion.Window = TimeSpan.FromMinutes(1);             
                    fixedoptaion.SegmentsPerWindow = 3; 
                    

                });

                opation.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.HttpContext.Response.WriteAsync("اِهدى شوية يا بطل! أنت عديت الحد المسموح بيه، جرب كمان دقيقة.", token);
                };

            });
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            services.AddDbContext<AppDbContext>(opation => opation.UseSqlServer(config.GetConnectionString("defualt"),
               
                // حط ال migration في مكان الكلاس في مكان اسم البروجيكت 
                opation2 =>
                {
                    opation2.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    opation2.EnableRetryOnFailure(); //"لو حصل فشل مؤقت في الاتصال بالداتا بيز، حاول تاني تلقائي"

                }
                ).UseExceptionProcessor(),
                ServiceLifetime.Scoped // حدد السيرفيز تعيش قد اي
            );
            var x = config.GetConnectionString("Redis");
            services.AddStackExchangeRedisCache(opation =>  //distrputed cash
            {
                opation.Configuration = x;
                opation.InstanceName = "Ecommerce_";
                 
            });
         
            services.AddScoped<iGenraic<Proudct>, genaricrepostry<Proudct>>(); // بقوله لو طلبت  ده تاخد ده 
            services.AddScoped<iGenraic<Catogry>, genaricrepostry<Catogry>>();
            services.AddScoped(typeof(IAppLogger<>), typeof(serilogloginadapter<>));
                       services.AddDefaultIdentity<AppUser>(opation =>
            {
                opation.SignIn.RequireConfirmedEmail=true;
                opation.Tokens.EmailConfirmationTokenProvider=TokenOptions.DefaultEmailProvider; //بيولد token لللايمال
                opation.Password.RequireNonAlphanumeric=false;
                opation.Password.RequiredLength=8;
                opation.Password.RequireLowercase=true;
                opation.Password.RequireUppercase=false;
                opation.Password.RequiredUniqueChars=1;
                opation.Password.RequireDigit=true;
                opation.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

            }).AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>();

            
            services.AddAuthentication(opation =>
            {
                opation.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;
                opation.DefaultScheme=JwtBearerDefaults.AuthenticationScheme;
                opation.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(opation =>
            {
                opation.SaveToken=false;
                opation.TokenValidationParameters=new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    RequireExpirationTime=true,
                    ValidAudience=config["jwt:Audience"],
                    ValidIssuer=config["jwt:Issuer"],
                    ClockSkew=TimeSpan.Zero,
                    IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["jwt:Key"]!))
                };
            });
            services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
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
            new string[] {}
        }
    });
            });
            services.AddMemoryCache();
            services.AddScoped<IUserMangment, Usermangment>();
            services.AddScoped<IRoleMangment, RoleMangment>();
            services.AddScoped<ItokenMangment, Tokenmangment>();
            services.AddScoped<Ipaymentmethod, paymentmethod>();
            services.AddScoped<ipayment, stripepaymentservies>();
            services.AddScoped<Icart, cart>();


            return services;
        }
      
        public static IApplicationBuilder useinfrastractorservies(this IApplicationBuilder builder)
        {
            builder.UseMiddleware<ExceptionMiddleware>();
            return builder;
        }
    }
}
