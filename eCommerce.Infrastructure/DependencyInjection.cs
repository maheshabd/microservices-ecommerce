using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            //TO DO: Add services here
            // infrastructure often contain low level codes like data access, caching
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<DapperDbContext>();
            return services;
        }
    }
}
