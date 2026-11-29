using Microsoft.Data.SqlClient;
using System.Data;
using DataAccess.Settings;
using DataAccess.DTOs.Department;
using DataAccess.DTOs.Commons;
namespace DataAccess.Data
{
    public class DepartmentData
    {
        // =========================================
        // 1. Get All Departments
        // =========================================

        public static PagedResultDTO<DepartmentDTO> GetAllDepartments(SearchDTO search)
        {
            var departmentsList = new PagedResultDTO<DepartmentDTO>()
            {
                PageNumber = search.PageNumber,
                PageSize = search.PageSize
            };

            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetAllDepartments", connection))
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
                            departmentsList.TotalCount =
                                Convert.ToInt32(reader["TotalCount"]);
                        }

                        // =====================================
                        // 2. Read Employees (Second Result)
                        // =====================================

                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                departmentsList.Data.Add(new DepartmentDTO
                                {
                                    DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")),
                                    DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
                                    Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("Description")),
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                });

                            }
                        }
                    }
                }
            }

            return departmentsList;
        }

        // =========================================
        // 1. Get All Active Departments
        // =========================================

        public static List<SimpleDepartmentDTO> GetAllDepartmentsByStatus(bool status)
        {
            var departmentsList = new List<SimpleDepartmentDTO>();

            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetAlDepartmentsByStatus", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@Status", SqlDbType.Bit)
                        .Value = status;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departmentsList.Add(new SimpleDepartmentDTO
                            {
                                DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")),
                                DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName"))
                                
                            });
                        }
                    }
                }
            }

            return departmentsList;
        }


        // =========================================
        // 2. Get Department By ID
        // =========================================

        public static DepartmentDTO? GetDepartmentById(int departmentID)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetDepartmentById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@DepartmentID", SqlDbType.Int)
                        .Value = departmentID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new DepartmentDTO
                            {
                                DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")),
                                DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
                                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("Description")),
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
        // 3. Add Department
        // =========================================

        public static int AddDepartment(DepartmentDTO departmentDTO)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_AddDepartment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 100)
                        .Value = departmentDTO.DepartmentName;

                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                        .Value = (object?)departmentDTO.Description ?? DBNull.Value;

                    SqlParameter outputID = new SqlParameter(
                        "@NewDepartmentID", SqlDbType.Int)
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
        // 4. Update Department
        // =========================================

        public static bool UpdateDepartment(DepartmentDTO departmentDTO)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_UpdateDepartment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@DepartmentID", SqlDbType.Int)
                        .Value = departmentDTO.DepartmentID;

                    command.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 100)
                        .Value = departmentDTO.DepartmentName;


                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                        .Value = (object?)departmentDTO.Description ?? DBNull.Value;


                    command.Parameters.Add("@IsActive", SqlDbType.Bit)
                        .Value = departmentDTO.IsActive;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected == 1;
                }
            }
        }


        // =========================================
        // 5. Deactivate Department
        // =========================================

        public static bool DeactivateDepartment(int departmentID)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_DeactivateDepartment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@DepartmentID", SqlDbType.Int)
                        .Value = departmentID;

                    connection.Open();

                    int rowsAffected = Convert.ToInt32(command.ExecuteScalar());

                    return rowsAffected == 1;
                }
            }
        }
    }
}
