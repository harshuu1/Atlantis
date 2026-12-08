using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ChangeManagement;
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
using Application.Modules.ChangeManagement.Queries;
using Entities.Models.Auth;

using DTOs.ChangeManagement.List;
using Services.Helper;
namespace Repositories
{
    public class ChangeManagementRepository(DbContext context, UserInfo userInfo) : IChangeManagement
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region ChangeManagement_AffectedAreas Mapping Methods

        public async Task DeleteChangeManagement_AffectedAreasMappingsByChangeManagementId(Int32 changemanagementId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(ChangeManagementSQLQuery.DeleteChangeManagement_AffectedAreasMappingsByChangeManagementId, new { ChangeManagementID = changemanagementId });
        }

        public async Task SaveChangeManagement_AffectedAreasMappings(List<ChangeManagement_AffectedAreasModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(ChangeManagementSQLQuery.InsertChangeManagement_AffectedAreasMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<ChangeManagementModel?> GetChangeManagementById(Int32  changemanagement)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ChangeManagementSQLQuery.GetById, "ChangeManagement", userPlantId) : ChangeManagementSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ChangeManagementModel?>(sqlById, new { Id = changemanagement, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ChangeManagementModel>> GetAllChangeManagement()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ChangeManagementSQLQuery.Get, "ChangeManagement", userPlantId) : ChangeManagementSQLQuery.Get;
               var result= await connection.QueryAsync<ChangeManagementModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetChangeManagement(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ChangeManagement.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["CoordinatorEmpId_Employee"] = "Employee_alias2.FirstName",
                ["RiskMatrixId_RiskMatrixBand"] = "RiskMatrixBand_alias3.BandName",
                ["AuthorizerEmpId_Employee"] = "Employee_alias4.FirstName",
                ["AffectedAreas_WorkLocation"] = "AffectedAreas_ms_values.AffectedAreas_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ChangeManagement].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ChangeManagementSQLQuery.BaseQuery,
                ChangeManagementSQLQuery.CountQuery,
                orderBy: "ChangeManagement.Id",
                tableAlias: "ChangeManagement",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ChangeManagementModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetChangeManagement_ChangeManagementListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ChangeManagement.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["CoordinatorEmpId_Employee"] = "Employee_alias2.FirstName",
                ["RiskMatrixId_RiskMatrixBand"] = "RiskMatrixBand_alias3.BandName",
                ["AuthorizerEmpId_Employee"] = "Employee_alias4.FirstName",
                ["AffectedAreas_WorkLocation"] = "AffectedAreas_ms_values.AffectedAreas_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ChangeManagement].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ChangeManagementSQLQuery.BaseQuery_ChangeManagementListProfile,
                ChangeManagementSQLQuery.CountQuery_ChangeManagementListProfile,
                orderBy: "ChangeManagement.Id",
                tableAlias: "ChangeManagement",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ChangeManagementListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateChangeManagement(ChangeManagementModel changemanagement)
        {
            changemanagement.CREATEDBY = _userInfo.UserId;
            changemanagement.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(changemanagement, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ChangeManagementSQLQuery.Create, changemanagement);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ChangeManagement" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateChangeManagement(ChangeManagementModel changemanagement)
        {
            changemanagement.MODIFIEDBY = _userInfo.UserId;
            changemanagement.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ChangeManagementSQLQuery.GetById, "ChangeManagement", userPlantId), new { Id = changemanagement.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(changemanagement, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ChangeManagementSQLQuery.Update, changemanagement);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = changemanagement.ID,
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

        public async Task<bool> DeleteChangeManagement(Int32 changemanagement)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ChangeManagementSQLQuery.Delete, "", userPlantId) : ChangeManagementSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = changemanagement, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ChangeManagementForm
        public async Task<CreationResponseModel<Int32>> CreateChangeManagementForm(ChangeManagementModel changemanagement)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(changemanagement, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ChangeManagementSQLQuery.CreateChangeManagementForm, changemanagement);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateChangeManagementForm(ChangeManagementModel changemanagement)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ChangeManagementSQLQuery.GetById, "ChangeManagement", userPlantId), new { Id = changemanagement.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(changemanagement, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ChangeManagementSQLQuery.UpdateChangeManagementForm, changemanagement);
             return new CreationResponseModel<Int32>{Id=changemanagement.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<ChangeManagementReferenceResponse>> GetChangeManagementDocumentReferencesAsync(Int32 changemanagementId)
        {
            using var connection = _context.CreateConnection();

            var response = new ChangeManagementReferenceResponse()
            {
                ChangeManagementId = changemanagementId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("ChangeManagementFormDocument", "ChangeManagementFormId", "ChangeManagementFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @changemanagementId";
            var refs = (await connection.QueryAsync<string>(sql, new { changemanagementId })).ToList();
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

            return new List<ChangeManagementReferenceResponse> { response };
        }
        public async Task<IEnumerable<ChangeManagementReferenceResponse>> GetChangeManagementReferencesAsync(Int32 changemanagementId)
        {
            var allResponses = new List<ChangeManagementReferenceResponse>();

            var documentResponses = await GetChangeManagementDocumentReferencesAsync(changemanagementId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
