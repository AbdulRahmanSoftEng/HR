using Microsoft.Data.SqlClient;
using System.Data;
using DataAccess.Settings;
using DataAccess.DTOs.User;
using DataAccess.DTOs.Commons;

namespace DataAccess.Data
{
    public class UserData
    {
        // =========================================
        // 1. Get All Users
        // =========================================

        public static PagedResultDTO<FullUserDTO> GetAllUsers(SearchDTO search)
        {
            var usersList = new PagedResultDTO<FullUserDTO>()
            {
                PageNumber = search.PageNumber,
                PageSize = search.PageSize
            };

            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetAllUsers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Search Parameters
                    command.Parameters.Add("@SearchBy", SqlDbType.NVarChar, 50)
                        .Value = search.SearchBy;

                    command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 100)
                        .Value = (object?)search.SearchText ?? DBNull.Value;

                    // Pagination Parameters
                    command.Parameters.Add("@PageNumber", SqlDbType.Int)
                        .Value = search.PageNumber;

                    command.Parameters.Add("@PageSize", SqlDbType.Int)
                        .Value = search.PageSize;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // =====================================
                        // 1. Read TotalCount (First Result)
                        // =====================================

                        if (reader.Read())
                        {
                            usersList.TotalCount =
                                Convert.ToInt32(reader["TotalCount"]);
                        }

                        // =====================================
                        // 2. Read Employees (Second Result)
                        // =====================================

                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                usersList.Data.Add(new FullUserDTO
                                {
                                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                    EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                    EmployeeCode = reader.GetString(reader.GetOrdinal("EmployeeCode")),
                                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                                    EmployeeIsActive = reader.GetBoolean(reader.GetOrdinal("EmployeeIsActive")),
                                    Username = reader.GetString(reader.GetOrdinal("Username")),
                                    RoleID = reader.GetInt32(reader.GetOrdinal("RoleID")),
                                    RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                                });
                            }
                        }
                    }
                }
            }

            return usersList;
        }


        // =========================================
        // 2. Get Full User By ID
        // =========================================

        public static FullUserDTO? GetFullUserById(int userID)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetFullUserById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new FullUserDTO
                            {
                                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                EmployeeCode = reader.GetString(reader.GetOrdinal("EmployeeCode")),
                                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                                Username = reader.GetString(reader.GetOrdinal("Username")),
                                RoleID = reader.GetInt32(reader.GetOrdinal("RoleID")),
                                RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                            };
                        }
                    }
                }
            }

            return null;
        }

        // =========================================
        // 2. Get Full User By Employee ID
        // =========================================

        public static UserWithRoleDTO? GetFullUserByEmpID(int empId)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetUserByEmpID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@EmployeeID", SqlDbType.Int)
                        .Value = empId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new UserWithRoleDTO
                            {
                                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                Username = reader.GetString(reader.GetOrdinal("Username")),
                                RoleID = reader.GetInt32(reader.GetOrdinal("RoleID")),
                                RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                                UserIsActive = reader.GetBoolean(reader.GetOrdinal("UserIsActive")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                            };
                        }
                    }
                }
            }

            return null;
        }


        // =========================================
        // 3. Get User By Username
        // =========================================

        public static LoginDTO? LoginUser(string username)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetUserByUsername", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 100)
                        .Value = username;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new LoginDTO
                            { 
                                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                Username = reader.GetString(reader.GetOrdinal("Username")),
                                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                                RoleID = reader.GetInt32(reader.GetOrdinal("RoleID")),
                                RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                                EmployeeIsActive = reader.GetBoolean(reader.GetOrdinal("EmployeeIsActive"))
                            };
                        }
                    }
                }
            }

            return null;
        }


        // =========================================
        // 4. Add User
        // =========================================

        public static int AddUser(UserDTO user)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_AddUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@EmployeeID", SqlDbType.Int)
                        .Value = user.EmployeeID;

                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 100)
                        .Value = user.Username;

                    command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255)
                        .Value = user.Password;

                    command.Parameters.Add("@RoleID", SqlDbType.Int)
                        .Value = user.RoleID;

                    SqlParameter outputID = new SqlParameter(
                        "@NewUserID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    command.Parameters.Add(outputID);

                    connection.Open();

                    command.ExecuteNonQuery();

                    return Convert.ToInt32(outputID.Value);
                }
            }
        }


        // =========================================
        // 5. Update User
        // =========================================

        public static bool UpdateUser(
            int userID,
            string username,
            string? passwordHash,
            int roleID)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_UpdateUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 100)
                        .Value = username;

                    command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255)
                        .Value = (object?)passwordHash ?? DBNull.Value;

                    command.Parameters.Add("@RoleID", SqlDbType.Int)
                        .Value = roleID;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected == 1;
                }
            }
        }


        // =========================================
        // 6. Set User Active Status
        // =========================================

        public static bool SetUserActiveStatus(int userID, bool isActive)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_SetUserActiveStatus", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    command.Parameters.Add("@IsActive", SqlDbType.Bit)
                        .Value = isActive;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected == 1;
                }
            }
        }
    }
}