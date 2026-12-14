using BuisnessLogic.Utilities;
using DataAccess.Data;
using DataAccess.DTOs.Auth.Token;
using DataAccess.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuisnessLogic
{
    public class RefreshToken
    {
        public enum enMode { AddNew = 0, Update = 1 }

        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public string RefreshTokenHash { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? RevokedByIp { get; set; }

        public RefreshTokenDTO RToken
        {
            get
            {
                return new RefreshTokenDTO
                {
                    UserID = this.UserID,
                    RefreshTokenHash = this.RefreshTokenHash,
                    ExpiresAt = this.ExpiresAt
                };
            }
        }
        public RefreshToken(RefreshTokenDTO RTDTO,
            enMode cMode = enMode.AddNew)
        {
            UserID = RTDTO.UserID;
            RefreshTokenHash = RTDTO.RefreshTokenHash;
            ExpiresAt = RTDTO.ExpiresAt;
            CreatedAt = RTDTO.CreatedAt;
            RevokedAt = RTDTO.RevokedAt;
            RevokedByIp = RTDTO.RevokedByIp;
        }

        private bool _AddNewRefreshToken()
        {
            UserID = RefreshTokenData.AddRefreshToken(
               RToken
            );

            return UserID > 0;
        }

        private bool _UpdateUser()
        {
            return false;
        }

        public static RefreshToken? GetRefreshTokenByUsername(string username)
        {
            RefreshTokenDTO? RTDTO = RefreshTokenData.GetRefreshTokenByUsername(username);
            if (RTDTO != null)
            {
                return new RefreshToken(RTDTO, enMode.Update);
            }
            return null;
        }

        public bool RefreshTokenRevoke(string ip)
        {
            return RefreshTokenData.RefreshTokenRevoke(this.UserID, ip);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewRefreshToken())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateUser();
            }

            return false;
        }


        public bool VerifyRefreshToken(string requestRefreshToken)
        {
            return RefreshTokenHasher.VerifyRefreshToken(
                requestRefreshToken: requestRefreshToken,
                oldRefreshToken: this.RefreshTokenHash);
        }

        public static string HashToken(string refreshToken)
        {
            return RefreshTokenHasher.HashToken(token: refreshToken);
        }
    }
}
