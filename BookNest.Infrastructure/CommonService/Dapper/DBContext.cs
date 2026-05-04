using BookNest.Domain.Common.Config;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Npgsql;
using System.Data;

namespace BookNest.Infrastructure.CommonService.Dapper
{
    public class DBContext
    {
        //private readonly string _connectionString;
        private readonly string _connectionString; // For PostgreSQL

        public DBContext(IOptions<DataConfig> config)
        {
            _connectionString = config.Value.DefaultConnection ?? string.Empty;
        }

        public NpgsqlConnection CreateConnection()
        {

            //string decryptedConn = EncryptionDecryption.GetDecrypt(_connectionString.Value.DefaultConnection ?? string.Empty); // Decrypt if needed
            //Conn = new NpgsqlConnection(_connectionString.Value.DefaultConnection ?? string.Empty); // For PostgreSQL

            // You can change SqlConnection to sql Connection or any other IDbConnection implementation as needed
            //return new SqlConnection(_connectionString);

            return new NpgsqlConnection(_connectionString);
        }
    }
}
