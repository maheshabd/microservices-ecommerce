using Dapper;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperDbContext dapperDbContext;

        public UserRepository(DapperDbContext dapperDbContext)
        {
            this.dapperDbContext = dapperDbContext;
        }
        public async Task<ApplicationUser?> AddUser(ApplicationUser? user)
        {
            var res = new ApplicationUser();

                string query = "INSERT INTO public.\"Users\"(\"UserId\", \"Email\", \"PersonName\", \"Gender\", \"Password\") VALUES (@UserId, @Email, @PersonName, @Gender, @Password)";


                int rows = await dapperDbContext._connection.ExecuteAsync(query, user);

                if (rows > 0)
                {
                    res = user;

                }
            
                return res;
        }

        public async Task<ApplicationUser?> GetUserByLoginAndPassword(string? email, string? Password)
        {
            string query = """ SELECT * FROM public."Users" WHERE "Email" = @Email AND "Password" = @Password """;

            var param = new { Email = email, Password = Password };
            return await dapperDbContext._connection.QueryFirstOrDefaultAsync<ApplicationUser>(query, param);
        }
    }
}
