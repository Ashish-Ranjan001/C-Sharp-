using Dapper;
using Microsoft.Data.SqlClient;
using Task_Management_System.Models;

namespace Task_Management_System.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionStr;

        public UserRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionStr = _configuration.GetConnectionString("ConnectionDb");
        }

        public async Task AddUserAsync(UserUIModel user)
        {
            string query = "INSERT INTO Users (Username, Email, Password, Role) VALUES (@Username, @Email, @Password, @Role)";
            using (var connection = new SqlConnection(_connectionStr))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(query, user);
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            string query = "DELETE FROM Users WHERE Id = @Id";
            using (var connection = new SqlConnection(_connectionStr))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(query, new { Id = id });
            }
        }

        public async Task<IEnumerable<UserUIModel>> GetAllUsersAsync()
        {
            string query = "SELECT * FROM Users";
            using (var connection = new SqlConnection(_connectionStr))
            {
                await connection.OpenAsync();
                return await connection.QueryAsync<UserUIModel>(query);
            }
        }

        public async Task<UserUIModel> GetUserByIdAsync(int id)
        {
            string query = "SELECT * FROM Users WHERE Id = @Id";
            using (var connection = new SqlConnection(_connectionStr))
            {
                await connection.OpenAsync();
                return await connection.QuerySingleOrDefaultAsync<UserUIModel>(query, new { Id = id });
            }
        }

        public async Task UpdateUserAsync(UserUIModel user)
        {
            string query = "UPDATE Users SET Username = @Username, Email = @Email, Password = @Password, Role = @Role WHERE Id = @Id";
            using (var connection = new SqlConnection(_connectionStr))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(query, user);
            }
        }
    }
}


//using AutoMapper;
//using Microsoft.EntityFrameworkCore;
//using Task_Management_System.DataBaseContext;
//using Task_Management_System.Models;
//namespace Task_Management_System.Repository
//{
//    public class UserRepository : IUserRepository
//    {
//        public readonly DatabaseContextFile dataBaseContext;
//        public readonly IMapper mapper;

//        public UserRepository(DatabaseContextFile dataBaseContext, IMapper mapper)
//        {
//            this.dataBaseContext = dataBaseContext;
//            this.mapper = mapper;
//        }

//        public async Task AddUserAsync(UserUIModel user)
//        {
//            if (user == null)
//            {
//                throw new ArgumentNullException(nameof(user));
//            }

//            var userEntity = mapper.Map<UserDBModel>(user); 
//            await dataBaseContext.Users.AddAsync(userEntity); 
//            await dataBaseContext.SaveChangesAsync();
//        }

//        public async Task DeleteUserAsync(int id)
//        {
//            var userEntity = await dataBaseContext.Users.FindAsync(id);
//            if (userEntity == null)
//            {
//                throw new KeyNotFoundException($"User with ID {id} not found.");
//            }

//            dataBaseContext.Users.Remove(userEntity);
//            await dataBaseContext.SaveChangesAsync();
//        }

//        public async Task<IEnumerable<UserUIModel>> GetAllUsersAsync()
//        {
//            var userEntities = await dataBaseContext.Users.ToListAsync();
//            return mapper.Map<IEnumerable<UserUIModel>>(userEntities);
//        }

//        public async Task<UserUIModel> GetUserByIdAsync(int id)
//        {
//            var userEntity = await dataBaseContext.Users.FindAsync(id);
//            if (userEntity == null)
//            {
//                throw new KeyNotFoundException($"User with ID {id} not found.");
//            }

//            return mapper.Map<UserUIModel>(userEntity);
//        }

//        public async Task UpdateUserAsync(UserUIModel user)
//        {
//            if (user == null)
//            {
//                throw new ArgumentNullException(nameof(user));
//            }

//            var userEntity = await dataBaseContext.Users.FindAsync(user.Id);
//            if (userEntity == null)
//            {
//                throw new KeyNotFoundException($"User with ID {user.Id} not found.");
//            }

//            userEntity.Username = user.Username;
//            userEntity.Email = user.Email;

//            dataBaseContext.Users.Update(userEntity);
//            await dataBaseContext.SaveChangesAsync();
//        }
//    }
//}


//using Dapper;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.Data.SqlClient;
//using Microsoft.EntityFrameworkCore;
//using Task_Management_System.Models;
//namespace Task_Management_System.Repository
//{
//    public class UserRepository : IUserRepository
//    {


//        private readonly IConfiguration _configuration;
//        private readonly string _connectionStr;

//        public UserRepository(IConfiguration configuration)
//        {
//            _configuration = configuration;
//            _connectionStr = _configuration.GetConnectionString("ConnectionDb");
//        }

//        public async Task AddUserAsync(UserUIModel user)
//        {

//            string query = "INSERT INTO Users (Username, Email, Password, Role) VALUES (@Username, @Email, @Password, @Role)";
//            using (var connection = new SqlConnection(_connectionStr))
//            {
//                await connection.OpenAsync();
//                await connection.ExecuteAsync(query, user);
//            }
//        }

//        public Task DeleteUserAsync(int id)
//        {
//          string querry = "DELETE FROM Users WHERE Id = @Id";
//            using (var connection = new SqlConnection(_connectionStr))
//            {
//                await connection.OpenAsync();
//                return connection.ExecuteAsync(querry, new { Id = id });
//            }
//        }

//        public Task<IEnumerable<UserUIModel>> GetAllUsersAsync()
//        {
//            string querry = "SELECT * FROM Users";
//            using (var connection = new SqlConnection(_connectionStr))
//            {
//                await connection.OpenAsync();
//                return connection.QueryAsync<UserUIModel>(querry);
//            }
//        }

//        public Task<UserUIModel> GetUserByIdAsync(int id)
//        {
//            string querry = "SELECT * FROM Users WHERE Id = @Id";
//            using (var connection = new SqlConnection(_connectionStr))
//            {
//                await connection.OpenAsync();
//                return connection.QuerySingleOrDefaultAsync<UserUIModel>(querry, new { Id = id });
//            }
//        }

//        public async Task UpdateUserAsync(UserUIModel user)
//        {
//            string querry = "UPDATE Users SET Username = @Username, Email = @Email, Password = @Password, Role = @Role WHERE Id = @Id";
//            using (var connection = new SqlConnection(_connectionStr))
//            {
//                await connection.OpenAsync();
//                return connection.ExecuteAsync(querry, user);
//            }
//        }
//    }
//} 