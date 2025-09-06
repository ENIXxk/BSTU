using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppL4_5.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;
        public UserRepository(SqlConnection connection, SqlTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public async Task<UserSnapshot> GetUserProfileAsync(int userId)
        {
            var user = new UserSnapshot();

            string query = @"
        SELECT 
            u.MailAddr as Email,
            ui.Name AS Name,
            ui.Second_Name AS Surname,
            ui.Phone_Number AS PhoneNumber
        FROM Users u
        JOIN UsersInfo ui ON u.IdU = ui.UserId
        WHERE u.IdU = @UserId;";

            using (var command = new SqlCommand(query, _connection, _transaction))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        user.Email = reader["Email"].ToString();
                        user.Name = reader["Name"].ToString();
                        user.Surname = reader["Surname"].ToString();
                        user.PhoneNumber = reader["PhoneNumber"].ToString();
                    }
                }
            }

            return user;
        }


        public async Task SaveUserProfileAsync(int userId, UserSnapshot user)
        {
            string query = @"
BEGIN
IF EXISTS (SELECT 1 FROM Users WHERE IdU = @UserId)
    UPDATE Users SET MailAddr = @Email WHERE IdU = @UserId;
ELSE
    INSERT INTO Users (IdU, MailAddr) VALUES (@UserId, @Email);

IF EXISTS (SELECT 1 FROM UsersInfo WHERE UserId = @UserId)
    UPDATE UsersInfo
    SET Name = @Name, Second_Name = @Surname, Phone_Number = @PhoneNumber
    WHERE UserId = @UserId;
ELSE
    INSERT INTO UsersInfo (UserId, Name, Second_Name, Phone_Number)
    VALUES (@UserId, @Name, @Surname, @PhoneNumber);
END;";

            using (var command = new SqlCommand(query, _connection, _transaction))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Email", user.Email ?? "");
                command.Parameters.AddWithValue("@Name", user.Name ?? "");
                command.Parameters.AddWithValue("@Surname", user.Surname ?? "");
                command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber ?? "");

                await command.ExecuteNonQueryAsync();
            }
        }

    }

}
