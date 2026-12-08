using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.HseInvestigation;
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
using Application.Modules.HseInvestigation.Queries;
using Entities.Models.Auth;

using DTOs.HseInvestigation.List;
using Services.Helper;
namespace Repositories
{
    public class HseInvestigationRepository(DbContext context, UserInfo userInfo) : IHseInvestigation
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region HseInvestigation_RootCauseFactors Mapping Methods

        public async Task DeleteHseInvestigation_RootCauseFactorsMappingsByHseInvestigationId(Int32 hseinvestigationId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(HseInvestigationSQLQuery.DeleteHseInvestigation_RootCauseFactorsMappingsByHseInvestigationId, new { HseInvestigationID = hseinvestigationId });
        }

        public async Task SaveHseInvestigation_RootCauseFactorsMappings(List<HseInvestigation_RootCauseFactorsModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(HseInvestigationSQLQuery.InsertHseInvestigation_RootCauseFactorsMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<HseInvestigationModel?> GetHseInvestigationById(Int32  hseinvestigation)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseInvestigationSQLQuery.GetById, "HseInvestigation", userPlantId) : HseInvestigationSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<HseInvestigationModel?>(sqlById, new { Id = hseinvestigation, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<HseInvestigationModel>> GetAllHseInvestigation()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseInvestigationSQLQuery.Get, "HseInvestigation", userPlantId) : HseInvestigationSQLQuery.Get;
               var result= await connection.QueryAsync<HseInvestigationModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetHseInvestigation(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseInvestigation.Id",
                ["HseIncidentId_HseIncident"] = "HseIncident_alias1.EventNumber",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["TeamLeadEmpId_Employee"] = "Employee_alias3.FirstName",
                ["RootCauseFactors_RootCauseFactor"] = "RootCauseFactors_ms_values.RootCauseFactors_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HseInvestigation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseInvestigationSQLQuery.BaseQuery,
                HseInvestigationSQLQuery.CountQuery,
                orderBy: "HseInvestigation.Id",
                tableAlias: "HseInvestigation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HseInvestigationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetHseInvestigation_HseInvestigationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseInvestigation.Id",
                ["HseIncidentId_HseIncident"] = "HseIncident_alias1.EventNumber",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["TeamLeadEmpId_Employee"] = "Employee_alias3.FirstName",
                ["RootCauseFactors_RootCauseFactor"] = "RootCauseFactors_ms_values.RootCauseFactors_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HseInvestigation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseInvestigationSQLQuery.BaseQuery_HseInvestigationListProfile,
                HseInvestigationSQLQuery.CountQuery_HseInvestigationListProfile,
                orderBy: "HseInvestigation.Id",
                tableAlias: "HseInvestigation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HseInvestigationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateHseInvestigation(HseInvestigationModel hseinvestigation)
        {
            hseinvestigation.CREATEDBY = _userInfo.UserId;
            hseinvestigation.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hseinvestigation, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(HseInvestigationSQLQuery.Create, hseinvestigation);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create HseInvestigation" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateHseInvestigation(HseInvestigationModel hseinvestigation)
        {
            hseinvestigation.MODIFIEDBY = _userInfo.UserId;
            hseinvestigation.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HseInvestigationSQLQuery.GetById, "HseInvestigation", userPlantId), new { Id = hseinvestigation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hseinvestigation, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(HseInvestigationSQLQuery.Update, hseinvestigation);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = hseinvestigation.ID,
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

        public async Task<bool> DeleteHseInvestigation(Int32 hseinvestigation)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseInvestigationSQLQuery.Delete, "", userPlantId) : HseInvestigationSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = hseinvestigation, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for HseInvestigationForm
        public async Task<CreationResponseModel<Int32>> CreateHseInvestigationForm(HseInvestigationModel hseinvestigation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hseinvestigation, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(HseInvestigationSQLQuery.CreateHseInvestigationForm, hseinvestigation);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateHseInvestigationForm(HseInvestigationModel hseinvestigation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HseInvestigationSQLQuery.GetById, "HseInvestigation", userPlantId), new { Id = hseinvestigation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hseinvestigation, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(HseInvestigationSQLQuery.UpdateHseInvestigationForm, hseinvestigation);
             return new CreationResponseModel<Int32>{Id=hseinvestigation.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<HseInvestigationReferenceResponse>> GetHseInvestigationDocumentReferencesAsync(Int32 hseinvestigationId)
        {
            using var connection = _context.CreateConnection();

            var response = new HseInvestigationReferenceResponse()
            {
                HseInvestigationId = hseinvestigationId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("HseInvestigationFormDocument", "HseInvestigationFormId", "HseInvestigationFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @hseinvestigationId";
            var refs = (await connection.QueryAsync<string>(sql, new { hseinvestigationId })).ToList();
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

            return new List<HseInvestigationReferenceResponse> { response };
        }
        public async Task<IEnumerable<HseInvestigationReferenceResponse>> GetHseInvestigationReferencesAsync(Int32 hseinvestigationId)
        {
            var allResponses = new List<HseInvestigationReferenceResponse>();

            var documentResponses = await GetHseInvestigationDocumentReferencesAsync(hseinvestigationId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
