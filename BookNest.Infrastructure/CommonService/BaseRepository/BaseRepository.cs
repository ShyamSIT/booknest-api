using BookNest.Infrastructure.CommonService.Dapper;
using Dapper;
using System.Data;
using Npgsql;

namespace BookNest.Infrastructure.CommonService.BaseRepository
{
    public class BaseRepository : IBaseRepository
    {
        #region Fields
        private readonly DBContext _dbContext;
        #endregion

        #region Constructor
        public BaseRepository(DBContext dBContext)
        {
            _dbContext = dBContext;
        }
        #endregion        

        #region SQL Methods

        public async Task<T> QueryFirstOrDefaultAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            //int? timeout = commandTimeout.HasValue && commandTimeout.Value > 0 ? commandTimeout.Value : null;
            using var Conn = _dbContext.CreateConnection();
            await Conn.OpenAsync();
            var R = await Conn.QueryFirstOrDefaultAsync<T>(sql, param, commandType: commandType ?? CommandType.StoredProcedure, commandTimeout: commandTimeout);
            await CloseConnAsync();
            return R;
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            //int? timeout = commandTimeout.HasValue && commandTimeout.Value > 0 ? commandTimeout.Value : null;
            using var Conn = _dbContext.CreateConnection();
            await Conn.OpenAsync();
            var R = await Conn.QueryAsync<T>(sql, param, commandType: commandType ?? CommandType.StoredProcedure, commandTimeout: commandTimeout);
            await CloseConnAsync();
            return R;

        }

        public async Task<int> ExecuteAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            //int? timeout = commandTimeout.HasValue && commandTimeout.Value > 0 ? commandTimeout.Value : null;
            using var Conn = _dbContext.CreateConnection();
            await Conn.OpenAsync();
            var R = await Conn.ExecuteAsync(sql, param, commandType: commandType ?? CommandType.StoredProcedure, commandTimeout: commandTimeout);
            await CloseConnAsync();
            return R;
        }

        public async Task<SqlMapper.GridReader> QueryMultipleAsync<T>(string sql, object? param = null, IDbTransaction? transaction = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            //int? timeout = commandTimeout.HasValue && commandTimeout.Value > 0 ? commandTimeout.Value : null;
            using var Conn = _dbContext.CreateConnection();
            if (Conn.State == ConnectionState.Closed)
                await Conn.OpenAsync();
            var R = await Conn.QueryMultipleAsync(sql, param, commandType: CommandType.StoredProcedure, commandTimeout: commandTimeout);
            return R;
        }

        public async Task CloseConnAsync()
        {
            using var Conn = _dbContext.CreateConnection();
            if (Conn.State == ConnectionState.Open)
                await Conn.CloseAsync();
        }

        #endregion
    }
}
