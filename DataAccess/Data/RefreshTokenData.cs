
using DataAccess.DTOs.Auth.Token;
using DataAccess.DTOs.User;
using DataAccess.Settings;
using Microsoft.Data.SqlClient;
using System.Data;
namespace DataAccess.Data
{
    public class RefreshTokenData
    {
        // =========================================
        // 1. Add Refresh Token
        // =========================================

        public static int AddRefreshToken(RefreshTokenDTO refreshToken)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_AddRefreshToken", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = refreshToken.UserID;

                    command.Parameters.Add(
                        "@RefreshTokenHash", SqlDbType.VarChar, 64)
                        .Value = refreshToken.RefreshTokenHash;

                    command.Parameters.Add("@ExpiresAt", SqlDbType.DateTime2)
                        .Value = refreshToken.ExpiresAt;

                    SqlParameter outputID = new SqlParameter(
                        "@NewInsertedID", SqlDbType.Int)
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

        public static RefreshTokenDTO? GetRefreshTokenByUsername(string username)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_GetRefreshTokenByUsername", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@Username", SqlDbType.NVarChar, 100)
                        .Value = username;
                        
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new RefreshTokenDTO
                            {
                                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                RefreshTokenHash = reader.GetString(reader.GetOrdinal("RefreshTokenHash")),
                                ExpiresAt = reader.GetDateTime(reader.GetOrdinal("ExpiresAt")),
                                CreatedAt = reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                RevokedAt = reader.IsDBNull(reader.GetOrdinal("RevokedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("RevokedAt")),
                                RevokedByIp = reader.IsDBNull(reader.GetOrdinal("RevokedByIp")) ? null : reader.GetString(reader.GetOrdinal("RevokedByIp"))
                            };
                        }
                    }
                }
            }

            return null;
        }

        public static bool RefreshTokenRevoke(int userID, string ip)
        {
            using (SqlConnection connection =
                   new SqlConnection(DbSettings.connection))
            {
                using (SqlCommand command =
                       new SqlCommand("SP_RefreshTokenRevoke", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@UserID", SqlDbType.Int)
                        .Value = userID;

                    command.Parameters.Add("@RevokedByIp", SqlDbType.VarChar, 50)
                        .Value = ip;

                    SqlParameter AffectedRows = new SqlParameter(
                         "@AffectedRows", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    command.Parameters.Add(AffectedRows);

                    connection.Open();

                    command.ExecuteScalar();

                    return Convert.ToInt32(AffectedRows.Value) > 0 ? true : false;
                }
            }

            return false;
        }
    }
}
