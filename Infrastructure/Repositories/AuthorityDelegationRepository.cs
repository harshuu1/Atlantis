using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.AuthorityDelegation;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using static DapperDB.DapperDbContext;
using Interfaces;
using System.Text;
using Services;
using Application.Modules.AuthorityDelegation.Queries;
using Entities.Models.Auth;

using DTOs.AuthorityDelegation.List;
using Services.Helper;
namespace Repositories
{
    public class AuthorityDelegationRepository(DbContext context, UserInfo userInfo) : IAuthorityDelegation
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<AuthorityDelegationModel?> GetAuthorityDelegationById(Int32  authoritydelegation)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<AuthorityDelegationModel?>(AuthorityDelegationSQLQuery.GetById, new { Id = authoritydelegation });


                return result;
        }
        public async Task<List<AuthorityDelegationModel>> GetAllAuthorityDelegation()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<AuthorityDelegationModel>(AuthorityDelegationSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetAuthorityDelegation(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AuthorityDelegation.Id",
                ["FromEmpId_Employee"] = "Employee_alias1.FirstName",
                ["ToEmpId_Employee"] = "Employee_alias2.FirstName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AuthorityDelegationSQLQuery.BaseQuery,
                AuthorityDelegationSQLQuery.CountQuery,
                orderBy: "AuthorityDelegation.Id",
                tableAlias: "AuthorityDelegation",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AuthorityDelegationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetAuthorityDelegation_AuthorityDelegationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "AuthorityDelegation.Id",
                ["FromEmpId_Employee"] = "Employee_alias1.FirstName",
                ["ToEmpId_Employee"] = "Employee_alias2.FirstName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                AuthorityDelegationSQLQuery.BaseQuery_AuthorityDelegationListProfile,
                AuthorityDelegationSQLQuery.CountQuery_AuthorityDelegationListProfile,
                orderBy: "AuthorityDelegation.Id",
                tableAlias: "AuthorityDelegation",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<AuthorityDelegationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateAuthorityDelegation(AuthorityDelegationModel authoritydelegation)
        {
            authoritydelegation.CREATEDBY = _userInfo.UserId;
            authoritydelegation.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(AuthorityDelegationSQLQuery.Create, authoritydelegation);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create AuthorityDelegation" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateAuthorityDelegation(AuthorityDelegationModel authoritydelegation)
        {
            authoritydelegation.MODIFIEDBY = _userInfo.UserId;
            authoritydelegation.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(AuthorityDelegationSQLQuery.Update, authoritydelegation);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = authoritydelegation.ID,
                    Message = "Updated and actions applied successfully"
                };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update the student. Please check if the ID is valid" };

            }
        }

        #endregion

        #region DELETE

        public async Task<bool> DeleteAuthorityDelegation(Int32 authoritydelegation)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(AuthorityDelegationSQLQuery.Delete, new { Id = authoritydelegation });
            return rows > 0;
        }

        #endregion

        #region Post & Put for AuthorityDelegationForm
        public async Task<CreationResponseModel<Int32>> CreateAuthorityDelegationForm(AuthorityDelegationModel authoritydelegation)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AuthorityDelegationSQLQuery.CreateAuthorityDelegationForm, authoritydelegation);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateAuthorityDelegationForm(AuthorityDelegationModel authoritydelegation)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(AuthorityDelegationSQLQuery.UpdateAuthorityDelegationForm, authoritydelegation);
             return new CreationResponseModel<Int32>{Id=authoritydelegation.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<AuthorityDelegationReferenceResponse>> GetAuthorityDelegationReferencesAsync(Int32 authoritydelegationId)
        {
            var allResponses = new List<AuthorityDelegationReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
