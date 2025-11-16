using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using RepoDb;
using RepoDb.Enumerations;

namespace Lab3_REGInventario.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly string _connectionString;

        public Repository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var result = await connection.QueryAsync<T>(id);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.QueryAllAsync<T>();
            }
        }

        public async Task<int> InsertAsync(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.InsertAsync<T, int>(entity);
            }
        }

        public async Task<int> UpdateAsync(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.UpdateAsync(entity);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return await connection.DeleteAsync<T>(id);
            }
        }
    }
}

