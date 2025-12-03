using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Laboratory_7.Data
{
    public static class Extensions
    {
        public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("PizzeriaDb");

            services.AddDbContext<DbPizzeria>(options =>
                options.UseMySql(connectionString, new MySqlServerVersion(new Version(10, 4, 32))));
        }
    }
}