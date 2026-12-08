using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PermitPrecautionLog;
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
using Application.Modules.PermitPrecautionLog.Queries;
using Entities.Models.Auth;

using DTOs.PermitPrecautionLog.List;
using Services.Helper;
namespace Repositories
{
    public class PermitPrecautionLogRepository(DbContext context, UserInfo userInfo) : IPermitPrecautionLog
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<PermitPrecautionLogModel?> GetPermitPrecautionLogById(Int32  permitprecautionlog)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<PermitPrecautionLogModel?>(PermitPrecautionLogSQLQuery.GetById, new { Id = permitprecautionlog });


                return result;
        }
        public async Task<List<PermitPrecautionLogModel>> GetAllPermitPrecautionLog()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<PermitPrecautionLogModel>(PermitPrecautionLogSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetPermitPrecautionLog(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitPrecautionLog.Id",
                ["PrecautionId_PermitPrecaution"] = "PermitPrecaution_alias1.PrecautionTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitPrecautionLogSQLQuery.BaseQuery,
                PermitPrecautionLogSQLQuery.CountQuery,
                orderBy: "PermitPrecautionLog.Id",
                tableAlias: "PermitPrecautionLog",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PermitPrecautionLogModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPermitPrecautionLog_PermitPrecautionLogListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitPrecautionLog.Id",
                ["PrecautionId_PermitPrecaution"] = "PermitPrecaution_alias1.PrecautionTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitPrecautionLogSQLQuery.BaseQuery_PermitPrecautionLogListProfile,
                PermitPrecautionLogSQLQuery.CountQuery_PermitPrecautionLogListProfile,
                orderBy: "PermitPrecautionLog.Id",
                tableAlias: "PermitPrecautionLog",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PermitPrecautionLogListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePermitPrecautionLog(PermitPrecautionLogModel permitprecautionlog)
        {
            permitprecautionlog.CREATEDBY = _userInfo.UserId;
            permitprecautionlog.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PermitPrecautionLogSQLQuery.Create, permitprecautionlog);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PermitPrecautionLog" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePermitPrecautionLog(PermitPrecautionLogModel permitprecautionlog)
        {
            permitprecautionlog.MODIFIEDBY = _userInfo.UserId;
            permitprecautionlog.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PermitPrecautionLogSQLQuery.Update, permitprecautionlog);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = permitprecautionlog.ID,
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

        public async Task<bool> DeletePermitPrecautionLog(Int32 permitprecautionlog)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(PermitPrecautionLogSQLQuery.Delete, new { Id = permitprecautionlog });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PermitPrecautionLogForm
        public async Task<CreationResponseModel<Int32>> CreatePermitPrecautionLogForm(PermitPrecautionLogModel permitprecautionlog)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PermitPrecautionLogSQLQuery.CreatePermitPrecautionLogForm, permitprecautionlog);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePermitPrecautionLogForm(PermitPrecautionLogModel permitprecautionlog)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PermitPrecautionLogSQLQuery.UpdatePermitPrecautionLogForm, permitprecautionlog);
             return new CreationResponseModel<Int32>{Id=permitprecautionlog.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<PermitPrecautionLogReferenceResponse>> GetPermitPrecautionLogReferencesAsync(Int32 permitprecautionlogId)
        {
            var allResponses = new List<PermitPrecautionLogReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
