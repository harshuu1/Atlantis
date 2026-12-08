using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.OperationalMetricsSheet;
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
using Application.Modules.OperationalMetricsSheet.Queries;
using Entities.Models.Auth;

using DTOs.OperationalMetricsSheet.List;
using Services.Helper;
namespace Repositories
{
    public class OperationalMetricsSheetRepository(DbContext context, UserInfo userInfo) : IOperationalMetricsSheet
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<OperationalMetricsSheetModel?> GetOperationalMetricsSheetById(Int32  operationalmetricssheet)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(OperationalMetricsSheetSQLQuery.GetById, "OperationalMetricsSheet", userPlantId) : OperationalMetricsSheetSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<OperationalMetricsSheetModel?>(sqlById, new { Id = operationalmetricssheet, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<OperationalMetricsSheetModel>> GetAllOperationalMetricsSheet()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(OperationalMetricsSheetSQLQuery.Get, "OperationalMetricsSheet", userPlantId) : OperationalMetricsSheetSQLQuery.Get;
               var result= await connection.QueryAsync<OperationalMetricsSheetModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetOperationalMetricsSheet(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "OperationalMetricsSheet.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[OperationalMetricsSheet].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                OperationalMetricsSheetSQLQuery.BaseQuery,
                OperationalMetricsSheetSQLQuery.CountQuery,
                orderBy: "OperationalMetricsSheet.Id",
                tableAlias: "OperationalMetricsSheet",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<OperationalMetricsSheetModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetOperationalMetricsSheet_OperationalMetricsSheetListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "OperationalMetricsSheet.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[OperationalMetricsSheet].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                OperationalMetricsSheetSQLQuery.BaseQuery_OperationalMetricsSheetListProfile,
                OperationalMetricsSheetSQLQuery.CountQuery_OperationalMetricsSheetListProfile,
                orderBy: "OperationalMetricsSheet.Id",
                tableAlias: "OperationalMetricsSheet",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<OperationalMetricsSheetListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateOperationalMetricsSheet(OperationalMetricsSheetModel operationalmetricssheet)
        {
            operationalmetricssheet.CREATEDBY = _userInfo.UserId;
            operationalmetricssheet.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(operationalmetricssheet, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(OperationalMetricsSheetSQLQuery.Create, operationalmetricssheet);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create OperationalMetricsSheet" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateOperationalMetricsSheet(OperationalMetricsSheetModel operationalmetricssheet)
        {
            operationalmetricssheet.MODIFIEDBY = _userInfo.UserId;
            operationalmetricssheet.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(OperationalMetricsSheetSQLQuery.GetById, "OperationalMetricsSheet", userPlantId), new { Id = operationalmetricssheet.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(operationalmetricssheet, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(OperationalMetricsSheetSQLQuery.Update, operationalmetricssheet);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = operationalmetricssheet.ID,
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

        public async Task<bool> DeleteOperationalMetricsSheet(Int32 operationalmetricssheet)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(OperationalMetricsSheetSQLQuery.Delete, "", userPlantId) : OperationalMetricsSheetSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = operationalmetricssheet, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for OperationalMetricsSheetForm
        public async Task<CreationResponseModel<Int32>> CreateOperationalMetricsSheetForm(OperationalMetricsSheetModel operationalmetricssheet)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(operationalmetricssheet, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(OperationalMetricsSheetSQLQuery.CreateOperationalMetricsSheetForm, operationalmetricssheet);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateOperationalMetricsSheetForm(OperationalMetricsSheetModel operationalmetricssheet)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(OperationalMetricsSheetSQLQuery.GetById, "OperationalMetricsSheet", userPlantId), new { Id = operationalmetricssheet.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(operationalmetricssheet, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(OperationalMetricsSheetSQLQuery.UpdateOperationalMetricsSheetForm, operationalmetricssheet);
             return new CreationResponseModel<Int32>{Id=operationalmetricssheet.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<OperationalMetricsSheetReferenceResponse>> GetOperationalMetricsSheetReferencesAsync(Int32 operationalmetricssheetId)
        {
            var allResponses = new List<OperationalMetricsSheetReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
