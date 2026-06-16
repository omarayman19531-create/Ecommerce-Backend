using ecomerce.domain.entity;
using ecommerce.application.dto.Identity;
using ecommerce.application.mapping;
using ecommerce.application.servies.implmentaion;
using ecommerce.application.servies.implmentaion.Autentaication;
using ecommerce.application.servies.implmentaion.cart;
using ecommerce.application.servies.interfacee;
using ecommerce.application.servies.interfacee.Authantication;
using ecommerce.application.servies.interfacee.cart;
using ecommerce.application.Validation.Authentaication;
using ecommerce.application.Validation.implmention;
using ecommerce.application.Validation.interfac;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace ecommerce.application.depencyinjection
{
   public static class Serviescontainer
    {
        public static IServiceCollection addapplicationservies( this IServiceCollection services)
        {
           
            services.AddAutoMapper(cfg => { }, typeof(Mappingconfig).Assembly);
            services.AddScoped<iproudcteservies, proudctservies>();
            services.AddScoped<icatogryservies, catogryservies>();
            services.AddScoped<IvalidationServies, validationservies>();
            services.AddValidatorsFromAssemblyContaining<CreateUserValid>();
            services.AddScoped<IAuthentacionServies, Authentication>();
            services.AddScoped<ipaymentservies, paymentservies>();
            services.AddScoped<ICheckServies, CheckoutServies>();


            return services;
        }
    }
}
