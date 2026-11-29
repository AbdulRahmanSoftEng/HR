using Microsoft.Data.SqlClient;
using System.Data;
using DataAccess.Settings;
using DataAccess.DTOs.Employee;
using DataAccess.DTOs.Commons;
using System.Security.AccessControl;

namespace DataAccess.Data
{
    public class EmployeeData
    {
        // =========================================
        // 1. Get All Employees
        // =========================================




        public static PagedResultDTO<EmployeeDTO> GetAllEmployees(
            SearchDTO search)
        {
            var result = new PagedResultDTO<EmployeeDTO>
            {
                PageNumber = search.PageNumber,
                PageSize = search.PageSize
            };

            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("sp_GetEmployees", connection))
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
                            result.TotalCount =
                                Convert.ToInt32(reader["TotalCount"]);
                        }

                        // =====================================
                        // 2. Read Employees (Second Result)
                        // =====================================

                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                result.Data.Add(new EmployeeDTO
                                {
                                    EmployeeID =
                                        reader.GetInt32(
                                            reader.GetOrdinal("EmployeeID")),

                                    EmployeeCode =
                                        reader.GetString(
                                            reader.GetOrdinal("EmployeeCode")),

                                    FullName =
                                        reader.GetString(
                                            reader.GetOrdinal("FullName")),

                                    Phone =
                                        reader.IsDBNull(
                                            reader.GetOrdinal("Phone"))
                                        ? null
                                        : reader.GetString(
                                            reader.GetOrdinal("Phone")),

                                    DepartmentID =
                                        reader.GetInt32(
                                            reader.GetOrdinal("DepartmentID")),

                                    DepartmentName =
                                        reader.GetString(
                                            reader.GetOrdinal("DepartmentName")),

                                    JobTitle =
                                        reader.IsDBNull(
                                            reader.GetOrdinal("JobTitle"))
                                        ? null
                                        : reader.GetString(
                                            reader.GetOrdinal("JobTitle")),

                                    IsActive =
                                        reader.GetBoolean(
                                            reader.GetOrdinal("IsActive")),

                                    CreatedAt =
                                        reader.GetDateTime(
                                            reader.GetOrdinal("CreatedAt"))
                                });
                            }
                        }
                    }
                }
            }

            return result;
        }

        // =========================================
        // 2. Get Employee By ID
        // =========================================

        public static EmployeeDTO? GetEmployeeById(int employeeID)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetEmployeeById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@EmployeeID", SqlDbType.Int)
                        .Value = employeeID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new EmployeeDTO
                            {
                                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                                EmployeeCode = reader.GetString(reader.GetOrdinal("EmployeeCode")),
                                FullName = reader.GetString(reader.GetOrdinal("FullName")),

                                Phone = reader.IsDBNull(reader.GetOrdinal("Phone"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("Phone")),

                                DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")),
                                DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),

                                JobTitle = reader.IsDBNull(reader.GetOrdinal("JobTitle"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("JobTitle")),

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
        // 3. Add Employee
        // =========================================

        public static int AddEmployee(EmployeeDTO employeeDTO)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_AddEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar, 20)
                        .Value = employeeDTO.EmployeeCode;

                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150)
                        .Value = employeeDTO.FullName;

                    command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20)
                        .Value = (object?)employeeDTO.Phone ?? DBNull.Value;

                    command.Parameters.Add("@DepartmentID", SqlDbType.Int)
                        .Value = employeeDTO.DepartmentID;

                    command.Parameters.Add("@JobTitle", SqlDbType.NVarChar, 100)
                        .Value = (object?)employeeDTO.JobTitle ?? DBNull.Value;

                    SqlParameter outputID = new SqlParameter(
                        "@NewEmployeeID", SqlDbType.Int)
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
        // 4. Update Employee
        // =========================================

        public static bool UpdateEmployee(EmployeeDTO employeeDTO)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_UpdateEmployee", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@EmployeeID", SqlDbType.Int)
                        .Value = employeeDTO.EmployeeID;

                    command.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar, 20)
                        .Value = employeeDTO.EmployeeCode;

                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150)
                        .Value = employeeDTO.FullName;

                    command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20)
                        .Value = (object?)employeeDTO.Phone ?? DBNull.Value;

                    command.Parameters.Add("@DepartmentID", SqlDbType.Int)
                        .Value = employeeDTO.DepartmentID;

                    command.Parameters.Add("@JobTitle", SqlDbType.NVarChar, 100)
                        .Value = (object?)employeeDTO.JobTitle ?? DBNull.Value;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected == 1;
                }
            }
        }


        // =========================================
        // 5. Set Employee Active Status
        // =========================================

        public static bool SetEmployeeActiveStatus(
            int employeeID, bool isActive)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_SetEmployeeActiveStatus", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@EmployeeID", SqlDbType.Int)
                        .Value = employeeID;

                    command.Parameters.Add("@IsActive", SqlDbType.Bit)
                        .Value = isActive;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected == 1;
                }
            }
        }

        // =========================================
        // 3. Delete Employee By Employee ID
        // =========================================

        public static bool DeleteEmployee(int employeeID)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_DeleteEmployeeByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@EmployeeID", SqlDbType.Int)
                        .Value = employeeID;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected == 1;
                }
            }
        }  
        
    }
}