using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.HseSafetyAlert;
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
using Application.Modules.HseSafetyAlert.Queries;
using Entities.Models.Auth;

using DTOs.HseSafetyAlert.List;
using Services.Helper;
namespace Repositories
{
    public class HseSafetyAlertRepository(DbContext context, UserInfo userInfo) : IHseSafetyAlert
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region HseSafetyAlert_TargetBusinessUnits Mapping Methods

        public async Task DeleteHseSafetyAlert_TargetBusinessUnitsMappingsByHseSafetyAlertId(Int32 hsesafetyalertId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(HseSafetyAlertSQLQuery.DeleteHseSafetyAlert_TargetBusinessUnitsMappingsByHseSafetyAlertId, new { HseSafetyAlertID = hsesafetyalertId });
        }

        public async Task SaveHseSafetyAlert_TargetBusinessUnitsMappings(List<HseSafetyAlert_TargetBusinessUnitsModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(HseSafetyAlertSQLQuery.InsertHseSafetyAlert_TargetBusinessUnitsMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<HseSafetyAlertModel?> GetHseSafetyAlertById(Int32  hsesafetyalert)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseSafetyAlertSQLQuery.GetById, "HseSafetyAlert", userPlantId) : HseSafetyAlertSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<HseSafetyAlertModel?>(sqlById, new { Id = hsesafetyalert, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<HseSafetyAlertModel>> GetAllHseSafetyAlert()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseSafetyAlertSQLQuery.Get, "HseSafetyAlert", userPlantId) : HseSafetyAlertSQLQuery.Get;
               var result= await connection.QueryAsync<HseSafetyAlertModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetHseSafetyAlert(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseSafetyAlert.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["TargetBusinessUnits_BusinessUnit"] = "TargetBusinessUnits_ms_values.TargetBusinessUnits_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HseSafetyAlert].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseSafetyAlertSQLQuery.BaseQuery,
                HseSafetyAlertSQLQuery.CountQuery,
                orderBy: "HseSafetyAlert.Id",
                tableAlias: "HseSafetyAlert",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HseSafetyAlertModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetHseSafetyAlert_HseSafetyAlertListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseSafetyAlert.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["TargetBusinessUnits_BusinessUnit"] = "TargetBusinessUnits_ms_values.TargetBusinessUnits_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HseSafetyAlert].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseSafetyAlertSQLQuery.BaseQuery_HseSafetyAlertListProfile,
                HseSafetyAlertSQLQuery.CountQuery_HseSafetyAlertListProfile,
                orderBy: "HseSafetyAlert.Id",
                tableAlias: "HseSafetyAlert",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HseSafetyAlertListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateHseSafetyAlert(HseSafetyAlertModel hsesafetyalert)
        {
            hsesafetyalert.CREATEDBY = _userInfo.UserId;
            hsesafetyalert.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hsesafetyalert, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(HseSafetyAlertSQLQuery.Create, hsesafetyalert);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create HseSafetyAlert" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateHseSafetyAlert(HseSafetyAlertModel hsesafetyalert)
        {
            hsesafetyalert.MODIFIEDBY = _userInfo.UserId;
            hsesafetyalert.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HseSafetyAlertSQLQuery.GetById, "HseSafetyAlert", userPlantId), new { Id = hsesafetyalert.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hsesafetyalert, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(HseSafetyAlertSQLQuery.Update, hsesafetyalert);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = hsesafetyalert.ID,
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

        public async Task<bool> DeleteHseSafetyAlert(Int32 hsesafetyalert)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseSafetyAlertSQLQuery.Delete, "", userPlantId) : HseSafetyAlertSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = hsesafetyalert, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for HseSafetyAlertForm
        public async Task<CreationResponseModel<Int32>> CreateHseSafetyAlertForm(HseSafetyAlertModel hsesafetyalert)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hsesafetyalert, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(HseSafetyAlertSQLQuery.CreateHseSafetyAlertForm, hsesafetyalert);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateHseSafetyAlertForm(HseSafetyAlertModel hsesafetyalert)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HseSafetyAlertSQLQuery.GetById, "HseSafetyAlert", userPlantId), new { Id = hsesafetyalert.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hsesafetyalert, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(HseSafetyAlertSQLQuery.UpdateHseSafetyAlertForm, hsesafetyalert);
             return new CreationResponseModel<Int32>{Id=hsesafetyalert.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<HseSafetyAlertReferenceResponse>> GetHseSafetyAlertDocumentReferencesAsync(Int32 hsesafetyalertId)
        {
            using var connection = _context.CreateConnection();

            var response = new HseSafetyAlertReferenceResponse()
            {
                HseSafetyAlertId = hsesafetyalertId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("HseSafetyAlertFormDocument", "HseSafetyAlertFormId", "HseSafetyAlertFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @hsesafetyalertId";
            var refs = (await connection.QueryAsync<string>(sql, new { hsesafetyalertId })).ToList();
            if (!refs.Any())
              continue;

                response.HasChildReferences = true;
                response.ChildTableNames.Add(map.FormName);
                var visible = refs.Take(3).ToList();
                 var remaining = refs.Count - visible.Count;
                if (remaining > 0)
                {
                     visible.Add($"+{remaining} more...");
                     response.MoreCountByTable[map.FormName] = remaining;
                }
                response.NamesByTable[map.FormName] = visible;
                response.DocumentName.AddRange(visible);
            }

            return new List<HseSafetyAlertReferenceResponse> { response };
        }
        public async Task<IEnumerable<HseSafetyAlertReferenceResponse>> GetHseSafetyAlertReferencesAsync(Int32 hsesafetyalertId)
        {
            var allResponses = new List<HseSafetyAlertReferenceResponse>();

            var documentResponses = await GetHseSafetyAlertDocumentReferencesAsync(hsesafetyalertId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
