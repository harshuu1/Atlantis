using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FscMealTrace;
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
using Application.Modules.FscMealTrace.Queries;
using Entities.Models.Auth;

using DTOs.FscMealTrace.List;
using Services.Helper;
namespace Repositories
{
    public class FscMealTraceRepository(DbContext context, UserInfo userInfo) : IFscMealTrace
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<FscMealTraceModel?> GetFscMealTraceById(Int32  fscmealtrace)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<FscMealTraceModel?>(FscMealTraceSQLQuery.GetById, new { Id = fscmealtrace });


                return result;
        }
        public async Task<List<FscMealTraceModel>> GetAllFscMealTrace()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<FscMealTraceModel>(FscMealTraceSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetFscMealTrace(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FscMealTrace.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FscMealTraceSQLQuery.BaseQuery,
                FscMealTraceSQLQuery.CountQuery,
                orderBy: "FscMealTrace.Id",
                tableAlias: "FscMealTrace",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FscMealTraceModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFscMealTrace_FscMealTraceListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FscMealTrace.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FscMealTraceSQLQuery.BaseQuery_FscMealTraceListProfile,
                FscMealTraceSQLQuery.CountQuery_FscMealTraceListProfile,
                orderBy: "FscMealTrace.Id",
                tableAlias: "FscMealTrace",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<FscMealTraceListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFscMealTrace(FscMealTraceModel fscmealtrace)
        {
            fscmealtrace.CREATEDBY = _userInfo.UserId;
            fscmealtrace.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FscMealTraceSQLQuery.Create, fscmealtrace);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FscMealTrace" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFscMealTrace(FscMealTraceModel fscmealtrace)
        {
            fscmealtrace.MODIFIEDBY = _userInfo.UserId;
            fscmealtrace.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FscMealTraceSQLQuery.Update, fscmealtrace);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = fscmealtrace.ID,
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

        public async Task<bool> DeleteFscMealTrace(Int32 fscmealtrace)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(FscMealTraceSQLQuery.Delete, new { Id = fscmealtrace });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FscMealTraceForm
        public async Task<CreationResponseModel<Int32>> CreateFscMealTraceForm(FscMealTraceModel fscmealtrace)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FscMealTraceSQLQuery.CreateFscMealTraceForm, fscmealtrace);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFscMealTraceForm(FscMealTraceModel fscmealtrace)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(FscMealTraceSQLQuery.UpdateFscMealTraceForm, fscmealtrace);
             return new CreationResponseModel<Int32>{Id=fscmealtrace.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<FscMealTraceReferenceResponse>> GetFscMealTraceReferencesAsync(Int32 fscmealtraceId)
        {
            var allResponses = new List<FscMealTraceReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
