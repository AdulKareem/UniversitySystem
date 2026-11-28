using Dapper;
using Dapper.Oracle;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using UniversitySystem.Core.Common;
using UniversitySystem.Core.Models;
using UniversitySystem.Core.Repository;

namespace UniversitySystem.Infra.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly IDbContext _dbContext;

        public LoginRepository(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public User? Authentication(Login login)
        {
            try
            {
                var p = new OracleDynamicParameters();

                p.Add(
                    "p_UsernameOrEmail",
                    login.Username,
                    OracleMappingType.Varchar2,
                    ParameterDirection.Input
                );

                p.Add(
                    "p_Result",
                    dbType: OracleMappingType.RefCursor,
                    direction: ParameterDirection.Output
                );

                var result = _dbContext.Connection.Query<User>(
                    "USER_PACKAGE.GetUserForLogin",
                    param: p,
                    commandType: CommandType.StoredProcedure
                );

                return result.FirstOrDefault();
            }
            catch (OracleException ex) when (ex.Number == 20001 || ex.Number == 20002)
            {
                return null;
            }
        }
    }
}