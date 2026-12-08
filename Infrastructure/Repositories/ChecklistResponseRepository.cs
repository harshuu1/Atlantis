using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ChecklistResponse;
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
using Application.Modules.ChecklistResponse.Queries;
using Entities.Models.Auth;

using DTOs.ChecklistResponse.List;
using Services.Helper;
namespace Repositories
{
    public class ChecklistResponseRepository(DbContext context, UserInfo userInfo) : IChecklistResponse
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ChecklistResponseModel?> GetChecklistResponseById(Int32  checklistresponse)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ChecklistResponseModel?>(ChecklistResponseSQLQuery.GetById, new { Id = checklistresponse });


                return result;
        }
        public async Task<List<ChecklistResponseModel>> GetAllChecklistResponse()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ChecklistResponseModel>(ChecklistResponseSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetChecklistResponse(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ChecklistResponse.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ChecklistResponseSQLQuery.BaseQuery,
                ChecklistResponseSQLQuery.CountQuery,
                orderBy: "ChecklistResponse.Id",
                tableAlias: "ChecklistResponse",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ChecklistResponseModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetChecklistResponse_ChecklistResponseListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ChecklistResponse.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ChecklistResponseSQLQuery.BaseQuery_ChecklistResponseListProfile,
                ChecklistResponseSQLQuery.CountQuery_ChecklistResponseListProfile,
                orderBy: "ChecklistResponse.Id",
                tableAlias: "ChecklistResponse",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ChecklistResponseListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateChecklistResponse(ChecklistResponseModel checklistresponse)
        {
            checklistresponse.CREATEDBY = _userInfo.UserId;
            checklistresponse.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ChecklistResponseSQLQuery.Create, checklistresponse);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ChecklistResponse" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateChecklistResponse(ChecklistResponseModel checklistresponse)
        {
            checklistresponse.MODIFIEDBY = _userInfo.UserId;
            checklistresponse.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ChecklistResponseSQLQuery.Update, checklistresponse);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = checklistresponse.ID,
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

        public async Task<bool> DeleteChecklistResponse(Int32 checklistresponse)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ChecklistResponseSQLQuery.Delete, new { Id = checklistresponse });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ChecklistResponseForm
        public async Task<CreationResponseModel<Int32>> CreateChecklistResponseForm(ChecklistResponseModel checklistresponse)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ChecklistResponseSQLQuery.CreateChecklistResponseForm, checklistresponse);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateChecklistResponseForm(ChecklistResponseModel checklistresponse)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ChecklistResponseSQLQuery.UpdateChecklistResponseForm, checklistresponse);
             return new CreationResponseModel<Int32>{Id=checklistresponse.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<ChecklistResponseReferenceResponse>> GetChecklistResponseReferencesAsync(Int32 checklistresponseId)
        {
            var allResponses = new List<ChecklistResponseReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
