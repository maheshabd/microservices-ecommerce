using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection connection;
        public DapperDbContext(IConfiguration configuration)
        {
            this._configuration = configuration;
            var constr = configuration.GetConnectionString("PostgresConnectionString");

            //create new npgsqlconnection with the received connection string
            connection = new NpgsqlConnection(constr); 
        }

        public IDbConnection _connection => connection;
    }
}
